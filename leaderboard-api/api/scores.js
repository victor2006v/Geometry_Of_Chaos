import { getDatabase } from '../lib/database.js';
import { isRateLimited } from '../lib/rateLimit.js';
import { parseDifficultyFilter, parseScore } from '../lib/validation.js';

const LEADERBOARD_SIZE = 10;
const MAX_BODY_LENGTH = 2000;

// The web version of the game runs on another site, so browsers need permission to call the API.
const CORS_HEADERS = {
  'Access-Control-Allow-Origin': '*',
  'Access-Control-Allow-Methods': 'GET, POST, OPTIONS',
  'Access-Control-Allow-Headers': 'Content-Type',
};

const reply = (body, status = 200) =>
  Response.json(body, { status, headers: { ...CORS_HEADERS, 'Cache-Control': 'no-store' } });
const fail = (status, error) => reply({ error }, status);

/** Browsers send this before a POST, to ask whether it is allowed. */
export function OPTIONS() {
  return new Response(null, { status: 204, headers: CORS_HEADERS });
}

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
    return reply({ scores });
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
    return reply({ saved: true }, 201);
  } catch (error) {
    console.error(error);
    return fail(503, 'Leaderboard unavailable');
  }
}
