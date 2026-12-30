# 06. テスト仕様

## 1. 方針

- ルール（`PieceOfCake.Core`）は Unity に依存しないため、**EditMode テストだけで高速に網羅** します（53 件、約 1 秒）。
- 全ステージを **参照解法で自動プレイ** し、★3・ミス 0 でクリアできることを毎回確認します。
- 同じ解法を HTML 試作品でも実行して得た「おとどけしたフレーム番号」と照合し、**移植がフレーム単位で正確** であることを保証します。
- 表示・UI は Play モードで目視確認し、[Screenshots](Screenshots) に記録しています。

## 2. 実行方法

- Unity：**Window ▸ General ▸ Test Runner ▸ EditMode ▸ Run All**
- コマンドライン（Unity）：

```bat
"C:\Program Files\Unity\Hub\Editor\6000.6.6f1\Editor\Unity.exe" -batchmode -nographics ^
  -projectPath "<プロジェクトのフォルダ>" ^
  -runTests -testPlatform EditMode -testResults results.xml -logFile -
```

- Unity なし（.NET 8）：同じテストコードをリンク参照して実行します。

```bash
dotnet test Tools/CoreTests/CoreTests.csproj
```

### CI

`.github/workflows/core.yml` が、PR と `main` への push のたびに上の「Unity なし」の方法で 53 件すべてを実行します。

- テストが使う Unity の API は `JsonUtility.FromJson` と `Application.dataPath` の 2 つだけで、`Tools/CoreTests/UnityStubs` の代用品に置き換えています。このため、`JsonUtility` 自体の挙動は CI では確かめていません。
- 表示・入力・UI（`PieceOfCake.Game` の `LevelJson` 以外）と Unity でのビルドは、CI の対象外です。

## 3. テスト一覧

| ファイル | 内容 |
|---|---|
| `StageSolutionTests` | 5 ステージを参照解法でプレイ：★3・ミス 0・完了（5 件）／試作品とおとどけフレームが一致（5 件）／同じ入力で同じ結果（決定性） |
| `MechanicsTests` | 押して倒す橋、軽いケーキを押す、重いケーキは押せない、チョコパワーで押せる、いちごパワー、ごちゅうもんは食べられない、切ると分かれる、チョコは切れない、アイスが溶けてもロスにならない、ゼリーで跳ねる、アリを踏む、アリに触れてミス→復活、トゲでミス→チェックポイントから復活、ごちゅうもん落下→復元、やり直しで食べたケーキが戻る、おとどけ→完了、完了後は進まない、★の計算 |
| `LevelDataTests` | 同梱 5 ステージが正しい、大文字/小文字のつながり、ごちゅうもんは単独ピース、看板の並び順、不正マップの拒否（8 種）、サイズ上限、負の par、不正 JSON の拒否（5 種） |

### テスト件数の内訳（53 件）

パラメータ化テストは、ケースごとに 1 件として数えます。

| ファイル | `[Test]` | `[TestCase]` | `[TestCaseSource]` の展開 | 計 |
|---|---|---|---|---|
| `StageSolutionTests` | 1（決定性） | 10（参照解法 5 ＋ フレーム一致 5） | — | 11 |
| `MechanicsTests` | 17 | 6（★の計算） | — | 23 |
| `LevelDataTests` | 6 | 5（不正 JSON） | 8（`MalformedMaps` の要素数＝不正マップ） | 19 |
| **合計** | **24** | **21** | **8** | **53** |

> 2026-12-30 に .NET 8（`Tools/CoreTests`）で実行し、53 件すべて成功しました。Unity の Test Runner での実行結果ではありません。

## 4. 補助クラス

| クラス | 役割 |
|---|---|
| `TestLevels` | 同梱データの読み込み、文字列マップから小さなステージを作る |
| `ScriptedPilot` | 試作品のデバッグ API（`go`, `hold`, `jump`, `runJump`, `cut`, `eat` など）と同じ動きをする自動操作 |
| `StageSolutions` | 各ステージの参照解法と、試作品でのおとどけフレーム（917, 1170, 1383, 1830, 1928） |

## 5. 参照解法の結果

| ステージ | ロス / 目標 | ミス | おとどけフレーム |
|---|---|---|---|
| 1 | 0 / 0 | 0 | 917 |
| 2 | 5 / 6 | 0 | 1170 |
| 3 | 2 / 2 | 0 | 1383 |
| 4 | 0 / 0 | 0 | 1830 |
| 5 | 3 / 4 | 0 | 1928 |

## 6. 手動確認（Play モード）

| 項目 | 結果 |
|---|---|
| タイトル → ステージえらび → プレイ → 結果の一連の流れ | OK |
| ステージ 1 を最後までプレイし ★3、セーブデータに保存 | OK |
| ステージ 3〜5 の表示（テーマ色、アイス・ゼリーの半透明、アリの向き） | OK |
| ポーズメニュー、日本語フォント表示 | OK |
