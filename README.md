# カンバン タスク管理

Windows向けのシンプルなカンバン方式タスク管理アプリケーション

## 機能

- **3列のカンバンボード**: TODO、進行中、完了
- **タスクの追加・編集・削除**: 直感的なUI
- **ドラッグ&ドロップ**: タスクを列間で移動
- **データの永続化**: JSONファイルで自動保存
- **レスポンシブデザイン**: ウィンドウサイズに応じて列とタスクカードが伸縮

## 必要な環境

- .NET 10.0 SDK
- Windows OS

## ビルド方法

```bash
dotnet build
```

## 実行方法

```bash
dotnet run
```

## 発行

```bash
dotnet publish -r win-x64
```

```bash
dotnet publish -c Release -r win-x64 --self-contained true
```

```bash
dotnet publish -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true
```

または、ビルド後の実行ファイルを直接起動：
```bash
.\bin\Debug\net10.0-windows\kanban.exe
```

## データ保存先

タスクデータは実行ファイルと同じフォルダに `tasks.json` として保存されます。

## 技術スタック

- **言語**: C# 10.0+
- **フレームワーク**: .NET 10.0
- **UI**: Windows Forms
- **データ形式**: JSON (System.Text.Json)
