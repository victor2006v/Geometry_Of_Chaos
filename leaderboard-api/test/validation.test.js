import assert from 'node:assert/strict';
import { test } from 'node:test';
import { parseDifficultyFilter, parseScore } from '../lib/validation.js';

const game = {
  name: 'VIC', score: 1500, lines: 8, level: 1, timePlayed: 92.4,
  difficulty: 2, ghostPiece: true, clicks: 3,
};

test('accepts a normal game', () => {
  assert.equal(parseScore(game).Name, 'VIC');
  assert.equal(parseScore(game).Score, 1500);
});

test('accepts a game with no lines', () => {
  assert.ok(parseScore({ ...game, score: 120, lines: 0 }));
});

test('drops unknown fields', () => {
  assert.equal('admin' in parseScore({ ...game, admin: true }), false);
});

for (const [reason, change] of Object.entries({
  'a lowercase name': { name: 'vic' },
  'a long name': { name: 'VICTOR' },
  'a query object as name': { name: { $gt: '' } },
  'a negative score': { score: -10 },
  'a score the game cannot give': { score: 1505 },
  'a score too high for its lines': { score: 999_990 },
  'a score sent as text': { score: '1500' },
  'an unknown difficulty': { difficulty: 4 },
  'a missing field': { clicks: undefined },
})) {
  test(`rejects ${reason}`, () => assert.equal(parseScore({ ...game, ...change }), null));
}

test('filters by difficulty only when asked to', () => {
  assert.deepEqual(parseDifficultyFilter('2'), { Difficulty: 2 });
  assert.deepEqual(parseDifficultyFilter(null), {});
});

test('rejects unknown difficulty filters', () => {
  for (const value of ['', '0', '4', '2.0', 'hard']) assert.equal(parseDifficultyFilter(value), null);
});

test('rejects bodies that are not objects', () => {
  assert.equal(parseScore(null), null);
  assert.equal(parseScore('VIC'), null);
});
