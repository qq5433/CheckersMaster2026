using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace CheckersMaster2026
{
    public partial class MainWindow : Window
    {
        private GameEngine game;
        private SessionManager sessionManager;
        private GameSession currentSession;
        private BoardPosition selectedPiece;
        private bool isGameActive;
        private bool isComputerThinking;
        private System.Windows.Threading.DispatcherTimer computerTimer;

        public MainWindow()
        {
            InitializeComponent();
            sessionManager = new SessionManager();
            ShowMenu();
        }

        private void ShowMenu()
        {
            isGameActive = false;
            if (computerTimer != null)
            {
                computerTimer.Stop();
                computerTimer = null;
            }

            var mainPanel = new StackPanel
            {
                Margin = new Thickness(20),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };

            // Заголовок меню
            var titleBorder = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(44, 62, 80)),
                Padding = new Thickness(20, 15, 20, 15),
                Margin = new Thickness(0, 0, 0, 30),
                Width = 500
            };
            titleBorder.Child = new TextBlock
            {
                Text = "⚙️ НАСТРОЙКИ ИГРЫ",
                FontSize = 22,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.White,
                HorizontalAlignment = HorizontalAlignment.Center
            };
            mainPanel.Children.Add(titleBorder);

            // Панель настроек
            var settingsPanel = new Border
            {
                Background = Brushes.White,
                Padding = new Thickness(25, 20, 25, 20),
                Width = 500,
                BorderBrush = new SolidColorBrush(Color.FromRgb(200, 200, 200)),
                BorderThickness = new Thickness(1)
            };

            var settingsStack = new StackPanel();

            // Размер доски
            var boardSizePanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Margin = new Thickness(0, 5, 0, 5),
                HorizontalAlignment = HorizontalAlignment.Center
            };
            boardSizePanel.Children.Add(new Label { Content = "📐 Размер доски:", Width = 180 });
            var boardSizeCombo = new ComboBox
            {
                Width = 150,
                FontSize = 14,
                Height = 30
            };
            boardSizeCombo.Items.Add("8 × 8 (классика)");
            boardSizeCombo.Items.Add("10 × 10 (русские)");
            boardSizeCombo.SelectedIndex = 0;
            boardSizePanel.Children.Add(boardSizeCombo);
            settingsStack.Children.Add(boardSizePanel);

            // Разделитель
            settingsStack.Children.Add(new Separator { Margin = new Thickness(0, 5, 0, 5) });

            // Правила
            var backwardCheck = new CheckBox
            {
                Content = "♻️ Разрешить взятие назад",
                IsChecked = false,
                FontSize = 14,
                Margin = new Thickness(0, 5, 0, 5)
            };
            settingsStack.Children.Add(backwardCheck);

            var queenLongCheck = new CheckBox
            {
                Content = "👑 Дамка ходит на любое расстояние",
                IsChecked = true,
                FontSize = 14,
                Margin = new Thickness(0, 5, 0, 5)
            };
            settingsStack.Children.Add(queenLongCheck);

            settingsStack.Children.Add(new Separator { Margin = new Thickness(0, 5, 0, 5) });

            // Цвет игрока
            var playerColorPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Margin = new Thickness(0, 5, 0, 5),
                HorizontalAlignment = HorizontalAlignment.Center
            };
            playerColorPanel.Children.Add(new Label { Content = "🎨 Играем за:", Width = 180 });
            var colorCombo = new ComboBox
            {
                Width = 150,
                FontSize = 14,
                Height = 30
            };
            colorCombo.Items.Add("⚪ Белые");
            colorCombo.Items.Add("⚫ Черные");
            colorCombo.SelectedIndex = 0;
            playerColorPanel.Children.Add(colorCombo);
            settingsStack.Children.Add(playerColorPanel);

            settingsStack.Children.Add(new Separator { Margin = new Thickness(0, 5, 0, 5) });

            // Режим игры
            var modePanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Margin = new Thickness(0, 5, 0, 5),
                HorizontalAlignment = HorizontalAlignment.Center
            };
            modePanel.Children.Add(new Label { Content = "👥 Режим игры:", Width = 180 });
            var modeCombo = new ComboBox
            {
                Width = 180,
                FontSize = 14,
                Height = 30
            };
            modeCombo.Items.Add("👤 Человек vs Человек");
            modeCombo.Items.Add("🤖 Человек vs Компьютер");
            modeCombo.Items.Add("🤖🤖 Компьютер vs Компьютер");
            modeCombo.SelectedIndex = 0;
            modePanel.Children.Add(modeCombo);
            settingsStack.Children.Add(modePanel);

            settingsPanel.Child = settingsStack;
            mainPanel.Children.Add(settingsPanel);

            // Кнопки
            var buttonPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Margin = new Thickness(0, 20, 0, 0),
                HorizontalAlignment = HorizontalAlignment.Center
            };

            var startButton = new Button
            {
                Content = "🚀 Начать игру",
                Width = 160
            };
            startButton.Click += (s, e) =>
            {
                int size = boardSizeCombo.SelectedIndex == 0 ? 8 : 10;
                bool backward = backwardCheck.IsChecked ?? false;
                bool queenLong = queenLongCheck.IsChecked ?? true;
                PieceColor playerColor = colorCombo.SelectedIndex == 0 ? PieceColor.White : PieceColor.Black;

                PlayerType whitePlayer = PlayerType.Human;
                PlayerType blackPlayer = PlayerType.Human;

                if (modeCombo.SelectedIndex == 1)
                {
                    if (playerColor == PieceColor.White)
                        blackPlayer = PlayerType.Computer;
                    else
                        whitePlayer = PlayerType.Computer;
                }
                else if (modeCombo.SelectedIndex == 2)
                {
                    whitePlayer = PlayerType.Computer;
                    blackPlayer = PlayerType.Computer;
                }

                StartGame(size, backward, queenLong, playerColor, whitePlayer, blackPlayer);
            };
            buttonPanel.Children.Add(startButton);

            var statsButton = new Button
            {
                Content = "📊 Статистика",
                Width = 160
            };
            statsButton.Click += (s, e) => ShowStatistics();
            buttonPanel.Children.Add(statsButton);

            var exitButton = new Button
            {
                Content = "❌ Выход",
                Width = 160,
                Background = new SolidColorBrush(Color.FromRgb(244, 67, 54))
            };
            exitButton.Click += (s, e) => Application.Current.Shutdown();
            buttonPanel.Children.Add(exitButton);

            mainPanel.Children.Add(buttonPanel);

            MainContent.Content = new ScrollViewer
            {
                Content = mainPanel,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Auto
            };
        }

        private void StartGame(int boardSize, bool backwardCapture, bool queenLongMove,
                              PieceColor playerColor, PlayerType whitePlayer, PlayerType blackPlayer)
        {
            game = new GameEngine(boardSize);
            game.AllowBackwardCapture = backwardCapture;
            game.AllowQueenLongMove = queenLongMove;
            game.PlayerColor = playerColor;
            game.WhitePlayer = whitePlayer;
            game.BlackPlayer = blackPlayer;
            game.CurrentTurn = PieceColor.White;

            currentSession = new GameSession
            {
                BoardSize = boardSize,
                AllowBackwardCapture = backwardCapture,
                AllowQueenLongMove = queenLongMove,
                WhitePlayerType = whitePlayer == PlayerType.Human ? "Человек" : "Компьютер",
                BlackPlayerType = blackPlayer == PlayerType.Human ? "Человек" : "Компьютер"
            };

            selectedPiece = null;
            isGameActive = true;
            isComputerThinking = false;
            ShowGameBoard();
        }

        private void ShowGameBoard()
        {
            var mainPanel = new Grid();
            mainPanel.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            mainPanel.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            var gamePanel = new Grid();
            gamePanel.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            gamePanel.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            gamePanel.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            gamePanel.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            gamePanel.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            // Информационная панель
            var infoPanel = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(44, 62, 80)),
                Padding = new Thickness(15, 10, 15, 10),
                Margin = new Thickness(0, 0, 0, 10)
            };

            var infoStack = new StackPanel { Orientation = Orientation.Horizontal };

            var turnText = new TextBlock
            {
                Text = $"🎯 Ход: {(game.CurrentTurn == PieceColor.White ? "⚪ Белые" : "⚫ Черные")}",
                FontSize = 18,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.White,
                Margin = new Thickness(0, 0, 20, 0)
            };
            infoStack.Children.Add(turnText);

            var statusText = new TextBlock
            {
                Text = game.IsComputerTurn() ? "🤖 Думает компьютер..." : "👤 Ваш ход",
                FontSize = 14,
                Foreground = Brushes.LightGray
            };
            infoStack.Children.Add(statusText);

            infoPanel.Child = infoStack;
            Grid.SetRow(infoPanel, 0);
            Grid.SetColumn(infoPanel, 0);
            Grid.SetColumnSpan(infoPanel, 2);
            gamePanel.Children.Add(infoPanel);

            // Доска
            var boardBorder = new Border
            {
                Background = Brushes.White,
                Padding = new Thickness(10),
                Margin = new Thickness(10),
                BorderBrush = new SolidColorBrush(Color.FromRgb(200, 200, 200)),
                BorderThickness = new Thickness(1),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };

            var boardGrid = new Grid();

            int size = game.BoardSize;
            double cellSize;
            if (size == 8)
            {
                cellSize = Math.Min(550 / size, 65);
            }
            else
            {
                cellSize = Math.Min(500 / size, 50);
            }

            for (int i = 0; i < size; i++)
            {
                boardGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(cellSize) });
                boardGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(cellSize) });
            }

            for (int row = 0; row < size; row++)
            {
                for (int col = 0; col < size; col++)
                {
                    var cell = new Border
                    {
                        BorderBrush = new SolidColorBrush(Color.FromRgb(180, 180, 180)),
                        BorderThickness = new Thickness(0.5),
                        Background = (row + col) % 2 == 0 ?
                            new SolidColorBrush(Color.FromRgb(240, 240, 240)) :
                            new SolidColorBrush(Color.FromRgb(120, 80, 60))
                    };

                    if ((row + col) % 2 != 0)
                    {
                        var piece = game.Board[row, col];
                        if (piece != null)
                        {
                            var pieceContainer = new Grid();

                            var ellipse = new Ellipse
                            {
                                Fill = piece.Color == PieceColor.White ?
                                    new SolidColorBrush(Color.FromRgb(255, 255, 255)) :
                                    new SolidColorBrush(Color.FromRgb(30, 30, 30)),
                                Stroke = piece.Color == PieceColor.White ?
                                    new SolidColorBrush(Color.FromRgb(50, 50, 50)) :
                                    new SolidColorBrush(Color.FromRgb(200, 200, 200)),
                                StrokeThickness = 2,
                                Width = cellSize * 0.8,
                                Height = cellSize * 0.8,
                                Tag = new BoardPosition(row, col)
                            };
                            pieceContainer.Children.Add(ellipse);

                            if (piece.IsKing)
                            {
                                var crown = new TextBlock
                                {
                                    Text = "♛",
                                    FontSize = cellSize * 0.5,
                                    Foreground = new SolidColorBrush(Color.FromRgb(255, 215, 0)),
                                    HorizontalAlignment = HorizontalAlignment.Center,
                                    VerticalAlignment = VerticalAlignment.Center,
                                    FontWeight = FontWeights.Bold
                                };
                                pieceContainer.Children.Add(crown);
                            }

                            cell.Child = pieceContainer;
                        }
                    }

                    int r = row, c = col;
                    cell.MouseDown += (s, e) => OnCellClick(r, c);
                    boardGrid.Children.Add(cell);
                    Grid.SetRow(cell, row);
                    Grid.SetColumn(cell, col);
                }
            }

            boardBorder.Child = boardGrid;
            Grid.SetRow(boardBorder, 1);
            Grid.SetColumn(boardBorder, 0);
            gamePanel.Children.Add(boardBorder);

            // Список ходов
            var movesBorder = new Border
            {
                Background = Brushes.White,
                Padding = new Thickness(15),
                Margin = new Thickness(10),
                BorderBrush = new SolidColorBrush(Color.FromRgb(200, 200, 200)),
                BorderThickness = new Thickness(1),
                Width = 250
            };

            var movesPanel = new StackPanel();
            movesPanel.Children.Add(new TextBlock
            {
                Text = "📜 ИСТОРИЯ ХОДОВ",
                FontWeight = FontWeights.Bold,
                FontSize = 14,
                Margin = new Thickness(0, 0, 0, 10),
                Foreground = new SolidColorBrush(Color.FromRgb(44, 62, 80))
            });

            var movesListBox = new ListBox
            {
                Height = 350,
                FontSize = 13,
                Background = new SolidColorBrush(Color.FromRgb(248, 248, 248)),
                BorderBrush = new SolidColorBrush(Color.FromRgb(200, 200, 200)),
                BorderThickness = new Thickness(1)
            };
            movesPanel.Children.Add(movesListBox);

            var moveCountText = new TextBlock
            {
                Text = "Всего ходов: 0",
                FontSize = 12,
                Foreground = new SolidColorBrush(Color.FromRgb(100, 100, 100)),
                Margin = new Thickness(0, 5, 0, 0)
            };
            movesPanel.Children.Add(moveCountText);

            movesBorder.Child = movesPanel;
            Grid.SetRow(movesBorder, 1);
            Grid.SetColumn(movesBorder, 1);
            gamePanel.Children.Add(movesBorder);

            // Кнопки управления
            var controlPanel = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(240, 240, 240)),
                Padding = new Thickness(15, 10, 15, 10),
                Margin = new Thickness(10, 10, 10, 0)
            };

            var controlStack = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Center
            };

            var surrenderButton = new Button
            {
                Content = "🏳️ Сдаться",
                Width = 140,
                Background = new SolidColorBrush(Color.FromRgb(244, 67, 54))
            };
            surrenderButton.Click += (s, e) => SurrenderGame();
            controlStack.Children.Add(surrenderButton);

            var menuButton = new Button
            {
                Content = "🏠 В меню",
                Width = 140
            };
            menuButton.Click += (s, e) =>
            {
                if (computerTimer != null)
                {
                    computerTimer.Stop();
                    computerTimer = null;
                }
                ShowMenu();
            };
            controlStack.Children.Add(menuButton);

            controlPanel.Child = controlStack;
            Grid.SetRow(controlPanel, 2);
            Grid.SetColumn(controlPanel, 0);
            Grid.SetColumnSpan(controlPanel, 2);
            gamePanel.Children.Add(controlPanel);

            mainPanel.Children.Add(gamePanel);
            MainContent.Content = mainPanel;

            UpdateBoard();

            // Запускаем компьютерный ход, если нужно
            if (isGameActive && !game.IsGameOver && game.IsComputerTurn())
            {
                StartComputerTurn();
            }
        }

        private void StartComputerTurn()
        {
            if (isComputerThinking || !isGameActive || game == null || game.IsGameOver) return;

            isComputerThinking = true;

            if (computerTimer != null)
            {
                computerTimer.Stop();
                computerTimer = null;
            }

            computerTimer = new System.Windows.Threading.DispatcherTimer();
            computerTimer.Interval = TimeSpan.FromMilliseconds(700);
            computerTimer.Tick += (s, e) =>
            {
                computerTimer.Stop();
                computerTimer = null;

                if (!isGameActive || game == null || game.IsGameOver)
                {
                    isComputerThinking = false;
                    return;
                }

                if (game.IsComputerTurn())
                {
                    bool moveMade = game.MakeComputerMove();
                    UpdateBoard();

                    if (moveMade && !game.IsGameOver)
                    {
                        // После хода проверяем, кто должен ходить
                        if (game.IsComputerTurn())
                        {
                            // Если снова компьютер (продолжение взятия или режим комп-комп)
                            isComputerThinking = false;
                            StartComputerTurn();
                        }
                        else
                        {
                            // Ход перешел к человеку или другому игроку
                            isComputerThinking = false;
                            // Если режим комп-комп, но ход перешел к компьютеру другой стороны
                            if (game.IsComputerTurn())
                            {
                                StartComputerTurn();
                            }
                            else
                            {
                                UpdateBoard();
                            }
                        }
                    }
                    else if (!moveMade || game.IsGameOver)
                    {
                        isComputerThinking = false;
                        UpdateBoard();
                    }
                    else
                    {
                        isComputerThinking = false;
                        UpdateBoard();
                    }
                }
                else
                {
                    isComputerThinking = false;
                    UpdateBoard();
                }
            };
            computerTimer.Start();
        }

        private void UpdateBoard()
        {
            if (!isGameActive || game == null) return;

            var mainGrid = MainContent.Content as Grid;
            if (mainGrid == null) return;

            var gamePanel = mainGrid.Children[0] as Grid;
            if (gamePanel == null) return;

            // Обновление информации о ходе
            var infoBorder = gamePanel.Children[0] as Border;
            if (infoBorder != null)
            {
                var infoStack = infoBorder.Child as StackPanel;
                if (infoStack != null && infoStack.Children.Count >= 2)
                {
                    var turnText = infoStack.Children[0] as TextBlock;
                    var statusText = infoStack.Children[1] as TextBlock;

                    if (turnText != null)
                    {
                        turnText.Text = $"🎯 Ход: {(game.CurrentTurn == PieceColor.White ? "⚪ Белые" : "⚫ Черные")}";
                    }

                    if (statusText != null)
                    {
                        if (game.IsComputerTurn())
                        {
                            statusText.Text = "🤖 Думает компьютер...";
                        }
                        else
                        {
                            statusText.Text = "👤 Ваш ход";
                        }
                    }
                }
            }

            // Обновление доски
            var boardBorder = gamePanel.Children[1] as Border;
            if (boardBorder != null)
            {
                var boardGrid = boardBorder.Child as Grid;
                if (boardGrid != null)
                {
                    int size = game.BoardSize;
                    for (int row = 0; row < size; row++)
                    {
                        for (int col = 0; col < size; col++)
                        {
                            var cell = boardGrid.Children[row * size + col] as Border;
                            if (cell != null && (row + col) % 2 != 0)
                            {
                                cell.Child = null;
                                var piece = game.Board[row, col];
                                if (piece != null)
                                {
                                    double cellSize = cell.ActualWidth > 0 ? cell.ActualWidth : 50;

                                    var pieceContainer = new Grid();

                                    var ellipse = new Ellipse
                                    {
                                        Fill = piece.Color == PieceColor.White ?
                                            new SolidColorBrush(Color.FromRgb(255, 255, 255)) :
                                            new SolidColorBrush(Color.FromRgb(30, 30, 30)),
                                        Stroke = piece.Color == PieceColor.White ?
                                            new SolidColorBrush(Color.FromRgb(50, 50, 50)) :
                                            new SolidColorBrush(Color.FromRgb(200, 200, 200)),
                                        StrokeThickness = 2,
                                        Width = cellSize * 0.8,
                                        Height = cellSize * 0.8
                                    };

                                    if (selectedPiece != null && selectedPiece.Row == row && selectedPiece.Col == col)
                                    {
                                        ellipse.Stroke = new SolidColorBrush(Colors.Yellow);
                                        ellipse.StrokeThickness = 4;
                                    }

                                    pieceContainer.Children.Add(ellipse);

                                    if (piece.IsKing)
                                    {
                                        var crown = new TextBlock
                                        {
                                            Text = "♛",
                                            FontSize = cellSize * 0.5,
                                            Foreground = new SolidColorBrush(Color.FromRgb(255, 215, 0)),
                                            HorizontalAlignment = HorizontalAlignment.Center,
                                            VerticalAlignment = VerticalAlignment.Center,
                                            FontWeight = FontWeights.Bold
                                        };
                                        pieceContainer.Children.Add(crown);
                                    }

                                    cell.Child = pieceContainer;
                                }
                            }
                        }
                    }
                }
            }

            // Обновление списка ходов
            var movesBorder = gamePanel.Children[2] as Border;
            if (movesBorder != null)
            {
                var movesPanel = movesBorder.Child as StackPanel;
                if (movesPanel != null && movesPanel.Children.Count >= 3)
                {
                    var listBox = movesPanel.Children[1] as ListBox;
                    var countText = movesPanel.Children[2] as TextBlock;

                    if (listBox != null)
                    {
                        listBox.Items.Clear();
                        int moveNumber = 1;
                        foreach (var move in game.Moves)
                        {
                            listBox.Items.Add($"{moveNumber}. {move.ToString()}");
                            moveNumber++;
                        }
                        if (listBox.Items.Count > 0)
                            listBox.ScrollIntoView(listBox.Items[listBox.Items.Count - 1]);
                    }

                    if (countText != null)
                    {
                        countText.Text = $"Всего ходов: {game.Moves.Count}";
                    }
                }
            }

            // Проверка окончания игры
            if (game.IsGameOver && isGameActive)
            {
                isGameActive = false;
                if (computerTimer != null)
                {
                    computerTimer.Stop();
                    computerTimer = null;
                }

                string resultText = "";
                string resultMessage = "";

                if (game.Result == GameResult.WhiteWins)
                {
                    resultText = "⚪ Победили белые! 🏆";
                    resultMessage = "Белые одержали победу!";
                }
                else if (game.Result == GameResult.BlackWins)
                {
                    resultText = "⚫ Победили черные! 🏆";
                    resultMessage = "Черные одержали победу!";
                }
                else
                {
                    resultText = "🤝 Ничья!";
                    resultMessage = "Игра завершилась вничью.";
                }

                MessageBox.Show($"Игра завершена!\n\n{resultMessage}\n\n{resultText}",
                              "🏁 Конец игры",
                              MessageBoxButton.OK,
                              MessageBoxImage.Information);

                // Сохранение сессии
                if (currentSession != null)
                {
                    currentSession.EndTime = DateTime.Now;
                    currentSession.Duration = currentSession.EndTime.Value - currentSession.StartTime;
                    currentSession.Winner = game.Result == GameResult.WhiteWins ? "Белые" :
                                            game.Result == GameResult.BlackWins ? "Черные" : "Ничья";

                    foreach (var move in game.Moves)
                    {
                        currentSession.MoveHistory.Add(move.ToString());
                    }
                    sessionManager.AddSession(currentSession);
                }
            }
            else if (isGameActive && !game.IsGameOver && game.IsComputerTurn() && !isComputerThinking)
            {
                // Если компьютер должен ходить, запускаем его ход
                StartComputerTurn();
            }
        }

        private void OnCellClick(int row, int col)
        {
            if (!isGameActive || game == null || game.IsGameOver) return;
            if (game.IsComputerTurn()) return;
            if (isComputerThinking) return;

            var piece = game.Board[row, col];

            if (selectedPiece == null)
            {
                // Выбор фишки
                if (piece != null && piece.Color == game.CurrentTurn)
                {
                    var validMoves = game.GetValidMoves(new BoardPosition(row, col));
                    if (validMoves.Count > 0)
                    {
                        selectedPiece = new BoardPosition(row, col);
                        UpdateBoard();
                    }
                    else
                    {
                        System.Media.SystemSounds.Beep.Play();
                    }
                }
            }
            else
            {
                // Попытка сделать ход
                if (selectedPiece.Row == row && selectedPiece.Col == col)
                {
                    selectedPiece = null;
                    UpdateBoard();
                    return;
                }

                if (game.MakeMove(selectedPiece, new BoardPosition(row, col)))
                {
                    selectedPiece = null;
                    UpdateBoard();

                    // Если после хода компьютера игра не закончилась и компьютер должен ходить
                    if (isGameActive && !game.IsGameOver && game.IsComputerTurn() && !isComputerThinking)
                    {
                        StartComputerTurn();
                    }
                }
                else
                {
                    selectedPiece = null;
                    UpdateBoard();
                    System.Media.SystemSounds.Beep.Play();
                }
            }
        }

        private void SurrenderGame()
        {
            if (game == null || game.IsGameOver) return;

            var result = MessageBox.Show("Вы уверены, что хотите сдаться?", "⚠️ Подтверждение",
                                        MessageBoxButton.YesNo,
                                        MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                isGameActive = false;
                if (computerTimer != null)
                {
                    computerTimer.Stop();
                    computerTimer = null;
                }

                game.IsGameOver = true;
                game.Result = game.CurrentTurn == PieceColor.White ? GameResult.BlackWins : GameResult.WhiteWins;

                if (currentSession != null)
                {
                    currentSession.EndTime = DateTime.Now;
                    currentSession.Duration = currentSession.EndTime.Value - currentSession.StartTime;
                    currentSession.Winner = game.Result == GameResult.WhiteWins ? "Белые" :
                                            game.Result == GameResult.BlackWins ? "Черные" : "Ничья";
                    foreach (var move in game.Moves)
                    {
                        currentSession.MoveHistory.Add(move.ToString());
                    }
                    sessionManager.AddSession(currentSession);
                }

                MessageBox.Show("Игра завершена досрочно!", "🏁 Конец игры",
                              MessageBoxButton.OK,
                              MessageBoxImage.Information);
                UpdateBoard();
            }
        }

        private void ShowStatistics()
        {
            if (computerTimer != null)
            {
                computerTimer.Stop();
                computerTimer = null;
            }

            var mainPanel = new StackPanel
            {
                Margin = new Thickness(20),
                HorizontalAlignment = HorizontalAlignment.Center
            };

            // Заголовок
            var titleBorder = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(44, 62, 80)),
                Padding = new Thickness(20, 15, 20, 15),
                Margin = new Thickness(0, 0, 0, 20),
                Width = 900
            };
            titleBorder.Child = new TextBlock
            {
                Text = "📊 СТАТИСТИКА ИГР",
                FontSize = 22,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.White,
                HorizontalAlignment = HorizontalAlignment.Center
            };
            mainPanel.Children.Add(titleBorder);

            var sessions = sessionManager.GetSessions();
            if (sessions.Count == 0)
            {
                var emptyBorder = new Border
                {
                    Background = Brushes.White,
                    Padding = new Thickness(30),
                    Width = 900,
                    BorderBrush = new SolidColorBrush(Color.FromRgb(200, 200, 200)),
                    BorderThickness = new Thickness(1)
                };
                emptyBorder.Child = new TextBlock
                {
                    Text = "📭 Нет сыгранных сессий\n\nНачните игру, чтобы появилась статистика.",
                    FontSize = 18,
                    Foreground = new SolidColorBrush(Color.FromRgb(100, 100, 100)),
                    HorizontalAlignment = HorizontalAlignment.Center,
                    TextAlignment = TextAlignment.Center
                };
                mainPanel.Children.Add(emptyBorder);
            }
            else
            {
                var scrollViewer = new ScrollViewer
                {
                    MaxHeight = 500,
                    HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
                    VerticalScrollBarVisibility = ScrollBarVisibility.Auto
                };

                var grid = new Grid
                {
                    Background = Brushes.White,
                    Margin = new Thickness(0, 0, 0, 10)
                };

                // Определение колонок
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(60) });
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(140) });
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(140) });
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(100) });
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(100) });
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(100) });
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(100) });
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(80) });

                // Заголовки
                string[] headers = { "№", "Начало", "Окончание", "Длительность", "Белые", "Черные", "Победитель", "Ходы" };
                for (int i = 0; i < headers.Length; i++)
                {
                    var header = new Border
                    {
                        BorderBrush = new SolidColorBrush(Color.FromRgb(200, 200, 200)),
                        BorderThickness = new Thickness(1),
                        Padding = new Thickness(8, 5, 8, 5),
                        Background = new SolidColorBrush(Color.FromRgb(44, 62, 80))
                    };
                    header.Child = new TextBlock
                    {
                        Text = headers[i],
                        FontWeight = FontWeights.Bold,
                        Foreground = Brushes.White,
                        TextAlignment = TextAlignment.Center,
                        FontSize = 13
                    };
                    Grid.SetColumn(header, i);
                    grid.Children.Add(header);
                }

                int row = 1;
                foreach (var session in sessions)
                {
                    grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

                    var cells = new string[]
                    {
                        session.SessionId.ToString(),
                        session.StartTime.ToString("dd.MM HH:mm"),
                        session.EndTime?.ToString("dd.MM HH:mm") ?? "-",
                        session.Duration.ToString(@"hh\:mm\:ss"),
                        session.WhitePlayerType,
                        session.BlackPlayerType,
                        session.Winner ?? "-"
                    };

                    for (int i = 0; i < cells.Length; i++)
                    {
                        var border = new Border
                        {
                            BorderBrush = new SolidColorBrush(Color.FromRgb(200, 200, 200)),
                            BorderThickness = new Thickness(1),
                            Padding = new Thickness(5),
                            Background = row % 2 == 0 ?
                                new SolidColorBrush(Color.FromRgb(248, 248, 248)) :
                                Brushes.White
                        };
                        border.Child = new TextBlock
                        {
                            Text = cells[i],
                            TextAlignment = TextAlignment.Center,
                            FontSize = 13,
                            Foreground = new SolidColorBrush(Color.FromRgb(50, 50, 50))
                        };
                        Grid.SetColumn(border, i);
                        Grid.SetRow(border, row);
                        grid.Children.Add(border);
                    }

                    // Кнопка просмотра ходов
                    var movesButton = new Button
                    {
                        Content = "📜",
                        Width = 35,
                        Height = 28,
                        FontSize = 14,
                        Margin = new Thickness(2),
                        Background = new SolidColorBrush(Color.FromRgb(52, 152, 219)),
                        Foreground = Brushes.White,
                        BorderThickness = new Thickness(0),
                        Cursor = Cursors.Hand
                    };
                    movesButton.Tag = session;
                    movesButton.Click += (s, e) =>
                    {
                        var btn = s as Button;
                        var sess = btn?.Tag as GameSession;
                        if (sess != null)
                        {
                            if (sess.MoveHistory.Count > 0)
                            {
                                var historyText = string.Join("\n", sess.MoveHistory);
                                var historyWindow = new Window
                                {
                                    Title = $"📜 История ходов (сессия {sess.SessionId})",
                                    Width = 400,
                                    Height = 500,
                                    WindowStartupLocation = WindowStartupLocation.CenterScreen,
                                    Background = new SolidColorBrush(Color.FromRgb(248, 248, 248))
                                };

                                var scrollViewerHistory = new ScrollViewer
                                {
                                    Margin = new Thickness(10)
                                };

                                var textBlockHistory = new TextBlock
                                {
                                    Text = historyText,
                                    FontSize = 14,
                                    FontFamily = new FontFamily("Consolas"),
                                    TextWrapping = TextWrapping.Wrap,
                                    Margin = new Thickness(5)
                                };

                                scrollViewerHistory.Content = textBlockHistory;
                                historyWindow.Content = scrollViewerHistory;
                                historyWindow.ShowDialog();
                            }
                            else
                            {
                                MessageBox.Show("В этой сессии нет истории ходов.",
                                              "Информация",
                                              MessageBoxButton.OK,
                                              MessageBoxImage.Information);
                            }
                        }
                    };
                    Grid.SetColumn(movesButton, 7);
                    Grid.SetRow(movesButton, row);
                    grid.Children.Add(movesButton);

                    row++;
                }

                scrollViewer.Content = grid;
                mainPanel.Children.Add(scrollViewer);
            }

            // Кнопка назад
            var backButton = new Button
            {
                Content = "🏠 В меню",
                Width = 150,
                Margin = new Thickness(0, 15, 0, 0),
                Background = new SolidColorBrush(Color.FromRgb(76, 175, 80))
            };
            backButton.Click += (s, e) => ShowMenu();
            mainPanel.Children.Add(backButton);

            var scrollMain = new ScrollViewer
            {
                Content = mainPanel,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Auto
            };

            MainContent.Content = scrollMain;
        }
    }
}

