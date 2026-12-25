# Leaderboard API

Small serverless API between the game and MongoDB. Players never receive the database
credentials: only the server knows them.

| Request | Result |
|---|---|
| `GET /api/scores?difficulty=1` | The ten best scores: `{"scores":[{"name":"VIC","score":1500}]}` |
| `POST /api/scores` | Saves a finished game |

`difficulty` is 1 (Classic), 2 (Hard) or 3 (Extreme). Without it, the scores of every difficulty are
returned together, including old ones saved before the difficulty was recorded.

Submissions are checked against the game's rules (for example, the highest score possible for the
number of cleared lines) and limited to five per minute and address. This stops junk and obvious
fakes, but a modified game can still send a believable score.

## Deploy (Vercel)

From this folder:

1. `npx vercel login`
2. `npx vercel link` and accept the defaults to create the project.
3. `npx vercel env add MONGODB_URI production` and paste the MongoDB Atlas connection string when asked.
4. `npx vercel --prod`
5. Open `https://<project>.vercel.app/api/scores`. It should answer with `{"scores":[...]}`.
6. Put that URL in `Url`, in `Assets/TetrisGame/Scripts/LeaderboardApi.cs`.

Vercel has no fixed outgoing address, so Atlas must allow `0.0.0.0/0` in **Network Access**. Use a
strong password and a database user limited to `readWrite` on `GEOMETRIADELCAOS`.

## Test

`npm install`, then `npm test`.
