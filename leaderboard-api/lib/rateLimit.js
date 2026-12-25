import { createHash } from 'node:crypto';

const WINDOW_MS = 60_000;
const MAX_PER_WINDOW = 5;

/** Counts a submission from this address and tells whether it is over the limit. */
export async function isRateLimited(database, address, now = Date.now()) {
  const window = Math.floor(now / WINDOW_MS);
  const key = createHash('sha256').update(`${address}:${window}`).digest('hex');

  const counter = await database.collection('RateLimits').findOneAndUpdate(
    { _id: key },
    { $inc: { count: 1 }, $setOnInsert: { expiresAt: new Date((window + 2) * WINDOW_MS) } },
    { upsert: true, returnDocument: 'after' },
  );
  return counter.count > MAX_PER_WINDOW;
}
