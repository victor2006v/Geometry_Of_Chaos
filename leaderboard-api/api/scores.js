import { getDatabase } from '../lib/database.js';
import { isRateLimited } from '../lib/rateLimit.js';
import { parseDifficultyFilter, parseScore } from '../lib/validation.js';

const LEADERBOARD_SIZE = 10;
const MAX_BODY_LENGTH = 2000;

const fail = (status, error) => Response.json({ error }, { status });

/** GET /api/scores?difficulty=1: the best scores, highest first. */
export async function GET(request) {
  const filter = parseDifficultyFilter(new URL(request.url).searchParams.get('difficulty'));
  if (!filter) return fail(400, 'Invalid difficulty');

  try {
    const database = await getDatabase();
    const documents = await database
      .collection('HighScoreCollection')
      .find(filter, { projection: { _id: 0, Name: 1, Score: 1 } })
      .sort({ Score: -1 })
      .limit(LEADERBOARD_SIZE)
      .toArray();

    const scores = documents.map(({ Name, Score }) => ({ name: Name, score: Score }));
    return Response.json({ scores }, { headers: { 'Cache-Control': 'no-store' } });
  } catch (error) {
    console.error(error);
    return fail(503, 'Leaderboard unavailable');
  }
}

/** POST /api/scores: saves one finished game. */
export async function POST(request) {
  const text = await request.text();
  if (text.length > MAX_BODY_LENGTH) return fail(413, 'Body too large');

  let body;
  try {
    body = JSON.parse(text);
  } catch {
    return fail(400, 'Invalid JSON');
  }

  const document = parseScore(body);
  if (!document) return fail(400, 'Invalid score');

  try {
    const database = await getDatabase();
    const address = request.headers.get('x-real-ip') ?? 'unknown';
    if (await isRateLimited(database, address)) return fail(429, 'Too many scores, try again later');

    await database.collection('HighScoreCollection').insertOne({ ...document, CreatedAt: new Date() });
    return Response.json({ saved: true }, { status: 201 });
  } catch (error) {
    console.error(error);
    return fail(503, 'Leaderboard unavailable');
  }
}
