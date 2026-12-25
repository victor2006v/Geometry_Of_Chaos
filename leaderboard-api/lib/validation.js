const DIFFICULTIES = [1, 2, 3]; // Classic, Hard, Extreme

const isIntegerBetween = (value, min, max) =>
  Number.isInteger(value) && value >= min && value <= max;

/**
 * Highest score the game's rules allow for a number of cleared lines, plus some slack.
 * A line is worth at most 600 points (tetris with the x2 star) and each piece at most 20.
 */
const maxScoreFor = (lines) => 2000 + lines * 700;

/**
 * MongoDB filter for the `difficulty` query parameter: everything if it is absent,
 * or null if it is not a known difficulty.
 */
export function parseDifficultyFilter(value) {
  if (value === null) return {};
  const difficulty = DIFFICULTIES.find((known) => String(known) === value);
  return difficulty ? { Difficulty: difficulty } : null;
}

/** Returns the MongoDB document for a submitted score, or null if it is not a possible game. */
export function parseScore(body) {
  if (body === null || typeof body !== 'object') return null;
  const { name, score, lines, level, timePlayed, difficulty, ghostPiece, clicks } = body;

  const valid =
    typeof name === 'string' && /^[A-Z]{3}$/.test(name) &&
    isIntegerBetween(lines, 0, 100_000) &&
    isIntegerBetween(score, 0, maxScoreFor(lines)) &&
    score % 10 === 0 &&
    isIntegerBetween(level, 1, 10_001) &&
    Number.isFinite(timePlayed) && timePlayed >= 0 && timePlayed <= 7 * 24 * 3600 &&
    DIFFICULTIES.includes(difficulty) &&
    typeof ghostPiece === 'boolean' &&
    isIntegerBetween(clicks, 0, 1_000_000);

  if (!valid) return null;

  // Field names match the documents written by earlier versions of the game.
  return {
    Name: name,
    Score: score,
    Lines_Destroyed: lines,
    Level: level,
    'Time Played': timePlayed,
    Difficulty: difficulty,
    'Ghost Piece': ghostPiece,
    'Total Clicks': clicks,
  };
}
