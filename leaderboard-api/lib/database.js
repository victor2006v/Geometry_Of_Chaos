import { MongoClient } from 'mongodb';

const DATABASE = 'GEOMETRIADELCAOS';

let databasePromise;

/** Connects once and reuses the connection while the serverless instance stays warm. */
export function getDatabase() {
  databasePromise ??= connect().catch((error) => {
    databasePromise = undefined; // Let the next request retry.
    throw error;
  });
  return databasePromise;
}

async function connect() {
  const uri = process.env.MONGODB_URI;
  if (!uri) throw new Error('MONGODB_URI is not set');

  const client = await new MongoClient(uri, {
    maxPoolSize: 5,
    serverSelectionTimeoutMS: 5000,
  }).connect();

  const database = client.db(DATABASE);
  await Promise.all([
    database.collection('HighScoreCollection').createIndex({ Difficulty: 1, Score: -1 }),
    // MongoDB deletes each rate-limit counter once it expires.
    database.collection('RateLimits').createIndex({ expiresAt: 1 }, { expireAfterSeconds: 0 }),
  ]);
  return database;
}
