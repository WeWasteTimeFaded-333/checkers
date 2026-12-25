using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace EdgeGame
{
    public partial class Form1 : Form
    {
        private const int BoardSize = 6;
        private const int White = 1, Black = 2;
        private const int Playing = 0, Draw = 3;
        private const string FileFilter = "Партия «Две на край» (*.edge)|*.edge";

        // Поля формы. 0 — пусто, 1 — белая шашка, 2 — чёрная.
        private int[] cells = new int[36];
        // Параллельные массивы: индекс 0 — белые, 1 — чёрные.
        private readonly string[] playerNames = { "Белые", "Чёрные" };
        private int[] scores = new int[2];
        // Ещё одна пара: начало и конец каждого хода с одинаковым индексом.
        // 12 шашек проходят максимум по 5 рядов, назад ходить нельзя.
        private int[] moveStarts = new int[60];
        private int[] moveEnds = new int[60];
        private int moveCount, quietMoves;
        private int currentPlayer = White;
        private int selectedCell = -1;
        private Panel previousPage;
        private readonly ListView historyList = new ListView();
        private readonly TextBox sizeBox = new TextBox();
        private readonly ComboBox colorBox = new ComboBox();
        private readonly RadioButton diamondOption = new RadioButton();
        private readonly RadioButton circleOption = new RadioButton();
        private readonly CheckBox hintsBox = new CheckBox();
        private readonly Color[] selectionColors = { Color.FromArgb(232,166,82), Color.SkyBlue, Color.PaleGreen };
        private int chipSize = 58, colorIndex;
        private bool useDiamond = true, showHints;

        public Form1()
        {
            InitializeComponent();
            ConfigureWindow();
            ConfigureBoard();
            CreateMenu();
            ConnectButtons();
            ResetGame();
            ShowPage(startPanel);
        }

        private void ConfigureWindow()
        {
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            ClientSize = new Size(960, 600);
            MinimumSize = Size;
            BackgroundImage = Forest();
            BackgroundImageLayout = ImageLayout.Stretch;
            foreach (Panel page in new Panel[] { game, startPanel, rules, finish })
                page.Anchor = AnchorStyles.None;
        }

        protected override void OnFormClosed(FormClosedEventArgs args)
        {
            if (BackgroundImage != null) BackgroundImage.Dispose();
            base.OnFormClosed(args);
        }

        private void ConfigureBoard()
        {
            board.AllowUserToAddRows = false;
            board.AllowUserToDeleteRows = false;
            board.AllowUserToResizeColumns = false;
            board.AllowUserToResizeRows = false;
            board.ReadOnly = true;
            board.RowHeadersVisible = false;
            board.ColumnHeadersVisible = false;
            board.BorderStyle = BorderStyle.None;
            board.ScrollBars = ScrollBars.None;
            board.RowTemplate.Height = 76;
            for (int column = 0; column < BoardSize; column++)
                board.Columns.Add(new DataGridViewTextBoxColumn { Width = 76 });
            board.Rows.Add(BoardSize);
            board.CellPainting += DrawSquare;
            board.CellClick += BoardClick;
        }

        private void ConnectButtons()
        {
            btnPlay3.Click += PlayClick;
            btnPlay9.Click += PlayClick;
            btnHelp1.Click += NavigationClick;
            btnHelp4.Click += NavigationClick;
            btnBack11.Click += NavigationClick;
            btnHome2.Click += NavigationClick;
            btnHome10.Click += NavigationClick;
            btnExit5.Click += NavigationClick;
        }

        private void CreateMenu()
        {
            MenuStrip menu = new MenuStrip();
            ToolStripMenuItem file = new ToolStripMenuItem("Файл");
            file.DropDownItems.Add("Открыть…", null, OpenClick);
            file.DropDownItems.Add("Сохранить…", null, SaveClick);
            ToolStripMenuItem settings = new ToolStripMenuItem("Оформление");
            settings.DropDownItems.Add(new ToolStripControlHost(CreateSettings()));
            settings.DropDownOpening += LoadSettings;
            ToolStripMenuItem history = new ToolStripMenuItem("Ходы");
            historyList.Size = new Size(340, 260);
            historyList.View = View.Details;
            historyList.FullRowSelect = true;
            historyList.Columns.Add("№", 45);
            historyList.Columns.Add("Игрок", 105);
            historyList.Columns.Add("Ход", 150);
            history.DropDownItems.Add(new ToolStripControlHost(historyList));
            ToolStripMenuItem help = new ToolStripMenuItem("Справка");
            help.DropDownItems.Add("О программе", null, AboutClick);
            menu.Items.AddRange(new ToolStripItem[] { file, settings, history, help });
            MainMenuStrip = menu;
            Controls.Add(menu);
        }

        private TableLayoutPanel CreateSettings()
        {
            TableLayoutPanel layout = new TableLayoutPanel();
            layout.Size = new Size(340, 150);
            layout.ColumnCount = 2;
            layout.RowCount = 4;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
            for (int row = 0; row < 4; row++)
                layout.RowStyles.Add(new RowStyle(SizeType.Percent, 25));
            layout.Controls.Add(new Label { Text = "Диаметр (40–60 пикс.)", Dock = DockStyle.Fill }, 0, 0);
            layout.Controls.Add(sizeBox, 1, 0);
            layout.Controls.Add(new Label { Text = "Цвет выделения", Dock = DockStyle.Fill }, 0, 1);
            colorBox.DropDownStyle = ComboBoxStyle.DropDownList;
            colorBox.Items.AddRange(new string[] { "Золотой", "Голубой", "Зелёный" });
            layout.Controls.Add(colorBox, 1, 1);
            diamondOption.Text = "Ромб";
            circleOption.Text = "Круг";
            layout.Controls.Add(diamondOption, 0, 2);
            layout.Controls.Add(circleOption, 1, 2);
            hintsBox.Text = "Подсказки ходов";
            hintsBox.Dock = DockStyle.Fill;
            layout.Controls.Add(hintsBox, 0, 3);
            Button applyButton = new Button { Text = "Применить", Dock = DockStyle.Fill };
            applyButton.Click += ApplyClick;
            layout.Controls.Add(applyButton, 1, 3);
            return layout;
        }

        private void LoadSettings(object sender, EventArgs args)
        {
            sizeBox.Text = chipSize.ToString();
            colorBox.SelectedIndex = colorIndex;
            diamondOption.Checked = useDiamond;
            circleOption.Checked = !useDiamond;
            hintsBox.Checked = showHints;
        }

        private bool ShowError(string message)
        {
            MessageBox.Show(this, message, "Проверьте данные", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        private bool ValidateInput(out int diameter)
        {
            diameter = 0;
            if (string.IsNullOrWhiteSpace(sizeBox.Text)) return ShowError("Введите диаметр шашки.");
            if (!int.TryParse(sizeBox.Text, out diameter)) return ShowError("Введите целое число от 40 до 60.");
            if (diameter < 40 || diameter > 60) return ShowError("Допустимый диаметр — от 40 до 60 пикселей.");
            if (colorBox.SelectedIndex < 0 || colorBox.SelectedIndex >= selectionColors.Length)
                return ShowError("Выберите цвет выделения из списка.");
            if (diamondOption.Checked == circleOption.Checked) return ShowError("Выберите ромб или круг.");
            return true;
        }

        private void ApplyClick(object sender, EventArgs args)
        {
            int diameter;
            if (!ValidateInput(out diameter)) return;
            ApplySettings(diameter);
            board.Invalidate();
        }

        private void ApplySettings(int diameter)
        {
            chipSize = diameter;
            colorIndex = colorBox.SelectedIndex;
            useDiamond = diamondOption.Checked;
            showHints = hintsBox.Checked;
        }

        private void ShowPage(Panel page)
        {
            foreach (Panel current in new Panel[] { startPanel, game, finish, rules })
                current.Visible = current == page;
            page.BringToFront();
            if (page != rules) previousPage = page;
        }

        private void NavigationClick(object sender, EventArgs args)
        {
            if (sender == btnExit5) Close();
            else if (sender == btnBack11) ShowPage(previousPage);
            else if (sender == btnHelp1 || sender == btnHelp4) ShowPage(rules);
            else ShowPage(startPanel);
        }

        private void PlayClick(object sender, EventArgs args)
        {
            ResetGame();
            RefreshGame();
            ShowPage(game);
        }

        private int[] InitialPosition()
        {
            int[] position = new int[36];
            for (int index = 0; index < position.Length; index++)
            {
                int row = index / BoardSize;
                int column = index % BoardSize;
                if ((row + column) % 2 == 0) continue;
                if (row < 2) position[index] = Black;
                if (row > 3) position[index] = White;
            }
            return position;
        }

        private void ResetGame()
        {
            cells = InitialPosition();
            scores = new int[2];
            moveCount = quietMoves = 0;
            selectedCell = -1;
            currentPlayer = White;
        }

        // Проверка геометрии одного шага или прыжка.
        private bool FitsMove(int[] position, int player, int start, int end, int distance)
        {
            if (start < 0 || start >= 36 || end < 0 || end >= 36) return false;
            if (position[start] != player || position[end] != 0) return false;
            int direction = player == White ? -1 : 1;
            if (end / 6 - start / 6 != direction * distance) return false;
            if (Math.Abs(end % 6 - start % 6) != distance) return false;
            return distance == 1 || position[(start + end) / 2] == 3 - player;
        }

        private bool HasMove(int[] position, int player, int distance)
        {
            int step = player == White ? -6 : 6;
            for (int start = 0; start < 36; start++)
            {
                if (position[start] != player) continue;
                int center = start + step * distance;
                if (FitsMove(position, player, start, center - distance, distance) ||
                    FitsMove(position, player, start, center + distance, distance)) return true;
            }
            return false;
        }

        private bool IsLegal(int[] position, int player, int start, int end)
        {
            int distance = HasMove(position, player, 2) ? 2 : 1;
            return FitsMove(position, player, start, end, distance);
        }

        private void BoardClick(object sender, DataGridViewCellEventArgs args)
        {
            if (args.RowIndex < 0 || args.ColumnIndex < 0) return;
            int index = args.RowIndex * 6 + args.ColumnIndex;
            if (cells[index] == currentPlayer) SelectChip(index);
            else if (IsLegal(cells, currentPlayer, selectedCell, index)) MakeMove(index);
            else ShowError(selectedCell < 0 ? "Сначала выберите свою шашку." : "Недопустимый ход. " + hint.Text);
        }

        private void SelectChip(int index)
        {
            selectedCell = selectedCell == index ? -1 : index;
            board.Invalidate();
        }

        private void MakeMove(int end)
        {
            moveStarts[moveCount] = selectedCell;
            moveEnds[moveCount] = end;
            moveCount++;
            ApplyMove(cells, scores, currentPlayer, selectedCell, end, ref quietMoves);
            currentPlayer = 3 - currentPlayer;
            selectedCell = -1;
            RefreshGame();
        }

        private void ApplyMove(int[] position, int[] points, int player, int start, int end, ref int quiet)
        {
            bool capture = Math.Abs(end / 6 - start / 6) == 2;
            bool goal = end / 6 == 0 || end / 6 == 5;
            position[start] = 0;
            if (capture) position[(start + end) / 2] = 0;
            if (goal) points[player - 1]++;
            else position[end] = player;
            quiet = capture || goal ? 0 : quiet + 1;
        }

        private int Result(int[] position, int[] points, int player, int quietCount)
        {
            if (points[0] >= 2) return White;
            if (points[1] >= 2) return Black;
            int[] possible = (int[])points.Clone();
            foreach (int chip in position)
                if (chip != 0) possible[chip - 1]++;
            if (possible[0] < 2 && possible[1] < 2) return Draw;
            if (possible[0] < 2) return Black;
            if (possible[1] < 2) return White;
            if (!HasMove(position, player, 1) && !HasMove(position, player, 2)) return 3 - player;
            return quietCount >= 30 ? Draw : Playing;
        }

        private void RefreshGame()
        {
            turn.Text = currentPlayer == White ? "Ход белых" : "Ход чёрных";
            points0.Text = scores[0] + "  /  2";
            points1.Text = scores[1] + "  /  2";
            quiet.Text = "Без взятий и зачётов   " + quietMoves + " / 30";
            hint.Text = HasMove(cells, currentPlayer, 2) ? "Взятие обязательно" : "По диагонали вперёд на 1 клетку";
            UpdateListView();
            board.Invalidate();
            int winner = Result(cells, scores, currentPlayer, quietMoves);
            if (winner == Playing) return;
            finishTitle.Text = winner == Draw ? "Ничья" : playerNames[winner - 1] + " победили";
            finishTag.Text = "ИТОГ ПАРТИИ     /     " + scores[0] + " : " + scores[1];
            ShowPage(finish);
        }

        private string Coordinate(int index)
        {
            return "ABCDEF"[index % 6].ToString() + (6 - index / 6);
        }

        private void UpdateListView()
        {
            historyList.Items.Clear();
            for (int index = 0; index < moveCount; index++)
            {
                ListViewItem item = historyList.Items.Add((index + 1).ToString());
                item.SubItems.Add(playerNames[index % 2]);
                item.SubItems.Add(Coordinate(moveStarts[index]) + " → " + Coordinate(moveEnds[index]));
            }
            if (moveCount > 0) historyList.EnsureVisible(moveCount - 1);
        }

        private void AboutClick(object sender, EventArgs args)
        {
            MessageBox.Show(this, "Две на край — шашки 6 × 6 для двоих.\nВыберите шашку и клетку назначения.\nЦель — провести две шашки до дальнего края.", "О программе");
        }

        private void SaveClick(object sender, EventArgs args)
        {
            using (SaveFileDialog dialog = new SaveFileDialog { Filter = FileFilter, DefaultExt = "edge" })
                if (dialog.ShowDialog(this) == DialogResult.OK) SaveGame(dialog.FileName);
        }

        private void SaveGame(string path)
        {
            string[] lines = new string[moveCount + 1];
            lines[0] = "EDGE-1";
            for (int index = 0; index < moveCount; index++)
                lines[index + 1] = moveStarts[index] + " " + moveEnds[index];
            try { File.WriteAllLines(path, lines); }
            catch (IOException error) { ShowError("Ошибка записи: " + error.Message); }
            catch (UnauthorizedAccessException) { ShowError("Нет права записи. Выберите другую папку."); }
        }

        private void OpenClick(object sender, EventArgs args)
        {
            using (OpenFileDialog dialog = new OpenFileDialog { Filter = FileFilter })
                if (dialog.ShowDialog(this) == DialogResult.OK) OpenGame(dialog.FileName);
        }

        private void OpenGame(string path)
        {
            string[] lines;
            try
            {
                if (new FileInfo(path).Length > 4096) { ShowError("Файл партии слишком большой."); return; }
                lines = File.ReadAllLines(path);
            }
            catch (IOException error) { ShowError("Ошибка чтения: " + error.Message); return; }
            catch (UnauthorizedAccessException) { ShowError("Нет права чтения файла."); return; }
            if (!TryRestore(lines)) { ShowError("Неверный формат партии или недопустимый ход."); return; }
            ShowPage(game);
            RefreshGame();
        }

        // До полной проверки файла все изменения остаются в локальных массивах.
        private bool TryRestore(string[] lines)
        {
            if (lines.Length == 0 || lines.Length > 61 || lines[0] != "EDGE-1") return false;
            int[] position = InitialPosition();
            int[] points = new int[2];
            int[] starts = new int[60], ends = new int[60];
            int player = White, count = 0;
            for (int index = 0; index < lines.Length - 1; index++)
            {
                string[] fields = lines[index + 1].Split(' ');
                if (fields.Length != 2 || !int.TryParse(fields[0], out starts[index]) ||
                    !int.TryParse(fields[1], out ends[index])) return false;
                if (Result(position, points, player, count) != Playing) return false;
                if (!IsLegal(position, player, starts[index], ends[index])) return false;
                ApplyMove(position, points, player, starts[index], ends[index], ref count);
                player = 3 - player;
            }
            cells = position;
            scores = points;
            moveStarts = starts;
            moveEnds = ends;
            moveCount = lines.Length - 1;
            currentPlayer = player;
            quietMoves = count;
            selectedCell = -1;
            return true;
        }

        private void DrawSquare(object sender, DataGridViewCellPaintingEventArgs args)
        {
            if (args.RowIndex < 0 || args.ColumnIndex < 0) return;
            int index = args.RowIndex * 6 + args.ColumnIndex;
            bool dark = (args.RowIndex + args.ColumnIndex) % 2 == 1;
            Color fill = ColorTranslator.FromHtml(dark ? "#376566" : "#C5DCC3");
            if (index == selectedCell) fill = selectionColors[colorIndex];
            else if (showHints && selectedCell >= 0 && IsLegal(cells, currentPlayer, selectedCell, index))
                fill = Color.FromArgb(142, 224, 195);
            using (SolidBrush brush = new SolidBrush(fill))
                args.Graphics.FillRectangle(brush, args.CellBounds);
            if (cells[index] != 0) DrawChip(args.Graphics, args.CellBounds, cells[index] == White);
            args.Handled = true;
        }

        private void DrawChip(Graphics canvas, Rectangle bounds, bool light)
        {
            GraphicsState state = canvas.Save();
            canvas.SmoothingMode = SmoothingMode.AntiAlias;
            int left = bounds.Left + (bounds.Width - chipSize) / 2;
            int top = bounds.Top + (bounds.Height - chipSize) / 2 - 2;
            using (SolidBrush shadow = new SolidBrush(Color.FromArgb(95, 0, 20, 30)))
                canvas.FillEllipse(shadow, left, top + 6, chipSize, chipSize);
            using (SolidBrush side = new SolidBrush(light ? Color.Peru : Color.FromArgb(7, 22, 32)))
                canvas.FillEllipse(side, left, top + 4, chipSize, chipSize);
            Rectangle face = new Rectangle(left, top, chipSize, chipSize);
            Color startColor = light ? Color.White : Color.FromArgb(78, 109, 117);
            Color endColor = light ? Color.FromArgb(246, 207, 136) : Color.FromArgb(11, 31, 42);
            using (LinearGradientBrush surface = new LinearGradientBrush(face, startColor, endColor, 55f))
                canvas.FillEllipse(surface, face);
            Color rim = light ? Color.FromArgb(181, 125, 61) : Color.FromArgb(133, 167, 168);
            using (Pen outline = new Pen(rim, 2))
                canvas.DrawEllipse(outline, left + 7, top + 7, chipSize - 14, chipSize - 14);
            DrawSymbol(canvas, left + chipSize / 2, top + chipSize / 2, rim);
            canvas.Restore(state);
        }

        private void DrawSymbol(Graphics canvas, int centerX, int centerY, Color color)
        {
            int radius = chipSize / 5;
            using (SolidBrush symbol = new SolidBrush(color))
            {
                if (useDiamond)
                    canvas.FillPolygon(symbol, new Point[] {
                        new Point(centerX, centerY - radius), new Point(centerX + radius / 2, centerY),
                        new Point(centerX, centerY + radius), new Point(centerX - radius / 2, centerY) });
                else canvas.FillEllipse(symbol, centerX - 6, centerY - 6, 12, 12);
            }
        }

        // Фон из исходного макета. Случайные числа повторяются при каждом запуске.
        private Bitmap Forest()
        {
            Bitmap landscape = new Bitmap(960, 600);
            Random random = new Random(24);
            using (Graphics canvas = Graphics.FromImage(landscape))
            {
                using (LinearGradientBrush sky = new LinearGradientBrush(new Rectangle(0, 0, 960, 340),
                    Color.FromArgb(58, 126, 150), Color.FromArgb(255, 230, 167), 90f))
                    canvas.FillRectangle(sky, 0, 0, 960, 600);
                canvas.FillEllipse(Brushes.LemonChiffon, 736, 48, 98, 98);
                for (int streak = 0; streak < 95; streak++)
                    canvas.FillRectangle(Brushes.Cornsilk, random.Next(960), random.Next(150), random.Next(2, 30), 1);
                string[] colors = { "#76A8A7", "#508C90", "#306A71", "#184D57", "#0D3341" };
                for (int layer = 0; layer < colors.Length; layer++)
                    using (SolidBrush trees = new SolidBrush(ColorTranslator.FromHtml(colors[layer])))
                        DrawTreeLine(canvas, trees, layer, random);
            }
            return landscape;
        }

        private void DrawTreeLine(Graphics canvas, Brush trees, int layer, Random random)
        {
            for (int left = -30; left < 990; left += 3)
            {
                int ground = 215 + 90 * layer + (int)(54 * Math.Sin(left / 104.0 + layer * 2));
                canvas.FillRectangle(trees, left, ground, 4, 650 - ground);
                if (random.Next(5) > 0) continue;
                int height = (layer + 1) * random.Next(14, 32);
                for (int branch = 0; branch < 5; branch++)
                {
                    int top = ground - height + branch * height / 6;
                    int width = (branch + 2) * height / 32;
                    int bottom = top + height * 2 / 5;
                    canvas.FillPolygon(trees, new Point[] { new Point(left, top),
                        new Point(left - width, bottom), new Point(left + width, bottom) });
                }
            }
        }
    }
}
