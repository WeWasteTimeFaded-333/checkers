namespace EdgeGame {
 partial class MainForm {
 private System.Windows.Forms.Panel game;
 private System.Windows.Forms.DataGridView board;
 private System.Windows.Forms.Label brand;
 private System.Windows.Forms.Label turn;
 private System.Windows.Forms.Label side0;
 private System.Windows.Forms.Label points0;
 private System.Windows.Forms.Label side1;
 private System.Windows.Forms.Label points1;
 private System.Windows.Forms.Label hint;
 private System.Windows.Forms.Label quiet;
 private System.Windows.Forms.Button btnHelp1;
 private System.Windows.Forms.Button btnHome2;
 private System.Windows.Forms.Panel startPanel;
 private System.Windows.Forms.Label startPanelTag;
 private System.Windows.Forms.Label startPanelTitle;
 private System.Windows.Forms.Button btnPlay3;
 private System.Windows.Forms.Button btnHelp4;
 private System.Windows.Forms.Button btnExit5;
 private System.Windows.Forms.Panel finish;
 private System.Windows.Forms.Label finishTag;
 private System.Windows.Forms.Label finishTitle;
 private System.Windows.Forms.Button btnPlay9;
 private System.Windows.Forms.Button btnHome10;
 private System.Windows.Forms.Panel rules;
 private System.Windows.Forms.Label rulesTitle;
 private System.Windows.Forms.Label rule0;
 private System.Windows.Forms.Label rule1;
 private System.Windows.Forms.Label rule2;
 private System.Windows.Forms.Label rule3;
 private System.Windows.Forms.Label rule4;
 private System.Windows.Forms.Label rule5;
 private System.Windows.Forms.Label rule6;
 private System.Windows.Forms.Label rule7;
 private System.Windows.Forms.Label rule8;
 private System.Windows.Forms.Button btnBack11;
 private void InitializeComponent(){
            this.game = new System.Windows.Forms.Panel();
            this.board = new System.Windows.Forms.DataGridView();
            this.brand = new System.Windows.Forms.Label();
            this.turn = new System.Windows.Forms.Label();
            this.side0 = new System.Windows.Forms.Label();
            this.points0 = new System.Windows.Forms.Label();
            this.side1 = new System.Windows.Forms.Label();
            this.points1 = new System.Windows.Forms.Label();
            this.hint = new System.Windows.Forms.Label();
            this.quiet = new System.Windows.Forms.Label();
            this.btnHelp1 = new System.Windows.Forms.Button();
            this.btnHome2 = new System.Windows.Forms.Button();
            this.startPanel = new System.Windows.Forms.Panel();
            this.startPanelTag = new System.Windows.Forms.Label();
            this.startPanelTitle = new System.Windows.Forms.Label();
            this.btnPlay3 = new System.Windows.Forms.Button();
            this.btnHelp4 = new System.Windows.Forms.Button();
            this.btnExit5 = new System.Windows.Forms.Button();
            this.finish = new System.Windows.Forms.Panel();
            this.finishTag = new System.Windows.Forms.Label();
            this.finishTitle = new System.Windows.Forms.Label();
            this.btnPlay9 = new System.Windows.Forms.Button();
            this.btnHome10 = new System.Windows.Forms.Button();
            this.rules = new System.Windows.Forms.Panel();
            this.rulesTitle = new System.Windows.Forms.Label();
            this.rule0 = new System.Windows.Forms.Label();
            this.rule1 = new System.Windows.Forms.Label();
            this.rule2 = new System.Windows.Forms.Label();
            this.rule3 = new System.Windows.Forms.Label();
            this.rule4 = new System.Windows.Forms.Label();
            this.rule5 = new System.Windows.Forms.Label();
            this.rule6 = new System.Windows.Forms.Label();
            this.rule7 = new System.Windows.Forms.Label();
            this.rule8 = new System.Windows.Forms.Label();
            this.btnBack11 = new System.Windows.Forms.Button();
            this.game.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.board)).BeginInit();
            this.startPanel.SuspendLayout();
            this.finish.SuspendLayout();
            this.rules.SuspendLayout();
            this.SuspendLayout();
            // 
            // game
            // 
            this.game.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(46)))), ((int)(((byte)(58)))));
            this.game.Controls.Add(this.board);
            this.game.Controls.Add(this.brand);
            this.game.Controls.Add(this.turn);
            this.game.Controls.Add(this.side0);
            this.game.Controls.Add(this.points0);
            this.game.Controls.Add(this.side1);
            this.game.Controls.Add(this.points1);
            this.game.Controls.Add(this.hint);
            this.game.Controls.Add(this.quiet);
            this.game.Controls.Add(this.btnHelp1);
            this.game.Controls.Add(this.btnHome2);
            this.game.Location = new System.Drawing.Point(44, 40);
            this.game.Name = "game";
            this.game.Size = new System.Drawing.Size(872, 520);
            this.game.TabIndex = 0;
            // 
            // board
            // 
            this.board.Location = new System.Drawing.Point(32, 32);
            this.board.Name = "board";
            this.board.Size = new System.Drawing.Size(456, 456);
            this.board.TabIndex = 0;
            // 
            // brand
            // 
            this.brand.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(46)))), ((int)(((byte)(58)))));
            this.brand.Font = new System.Drawing.Font("Georgia", 34F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.brand.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(208)))), ((int)(((byte)(130)))));
            this.brand.Location = new System.Drawing.Point(512, 24);
            this.brand.Name = "brand";
            this.brand.Size = new System.Drawing.Size(330, 55);
            this.brand.TabIndex = 1;
            this.brand.Text = "Две на край";
            this.brand.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // turn
            // 
            this.turn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(72)))), ((int)(((byte)(84)))));
            this.turn.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.turn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(224)))), ((int)(((byte)(195)))));
            this.turn.Location = new System.Drawing.Point(528, 94);
            this.turn.Name = "turn";
            this.turn.Size = new System.Drawing.Size(300, 46);
            this.turn.TabIndex = 2;
            this.turn.Text = "Ход белых";
            this.turn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // side0
            // 
            this.side0.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(46)))), ((int)(((byte)(58)))));
            this.side0.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.side0.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(244)))), ((int)(((byte)(214)))));
            this.side0.Location = new System.Drawing.Point(532, 155);
            this.side0.Name = "side0";
            this.side0.Size = new System.Drawing.Size(150, 52);
            this.side0.TabIndex = 3;
            this.side0.Text = "Белые";
            this.side0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // points0
            // 
            this.points0.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(46)))), ((int)(((byte)(58)))));
            this.points0.Font = new System.Drawing.Font("Segoe UI", 23F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.points0.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(208)))), ((int)(((byte)(130)))));
            this.points0.Location = new System.Drawing.Point(686, 155);
            this.points0.Name = "points0";
            this.points0.Size = new System.Drawing.Size(134, 52);
            this.points0.TabIndex = 4;
            this.points0.Text = "0  /  2";
            this.points0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // side1
            // 
            this.side1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(46)))), ((int)(((byte)(58)))));
            this.side1.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.side1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(244)))), ((int)(((byte)(214)))));
            this.side1.Location = new System.Drawing.Point(532, 211);
            this.side1.Name = "side1";
            this.side1.Size = new System.Drawing.Size(150, 52);
            this.side1.TabIndex = 5;
            this.side1.Text = "Чёрные";
            this.side1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // points1
            // 
            this.points1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(46)))), ((int)(((byte)(58)))));
            this.points1.Font = new System.Drawing.Font("Segoe UI", 23F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.points1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(208)))), ((int)(((byte)(130)))));
            this.points1.Location = new System.Drawing.Point(686, 211);
            this.points1.Name = "points1";
            this.points1.Size = new System.Drawing.Size(134, 52);
            this.points1.TabIndex = 6;
            this.points1.Text = "0  /  2";
            this.points1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // hint
            // 
            this.hint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(46)))), ((int)(((byte)(58)))));
            this.hint.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.hint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(224)))), ((int)(((byte)(195)))));
            this.hint.Location = new System.Drawing.Point(520, 270);
            this.hint.Name = "hint";
            this.hint.Size = new System.Drawing.Size(314, 40);
            this.hint.TabIndex = 7;
            this.hint.Text = "Проведите две шашки до края";
            this.hint.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // quiet
            // 
            this.quiet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(46)))), ((int)(((byte)(58)))));
            this.quiet.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.quiet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(244)))), ((int)(((byte)(214)))));
            this.quiet.Location = new System.Drawing.Point(520, 313);
            this.quiet.Name = "quiet";
            this.quiet.Size = new System.Drawing.Size(314, 32);
            this.quiet.TabIndex = 8;
            this.quiet.Text = "Без взятий и зачётов   0 / 30";
            this.quiet.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnHelp1
            // 
            this.btnHelp1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(72)))), ((int)(((byte)(84)))));
            this.btnHelp1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHelp1.FlatAppearance.BorderSize = 0;
            this.btnHelp1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHelp1.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnHelp1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(244)))), ((int)(((byte)(214)))));
            this.btnHelp1.Location = new System.Drawing.Point(528, 435);
            this.btnHelp1.Name = "btnHelp1";
            this.btnHelp1.Size = new System.Drawing.Size(142, 46);
            this.btnHelp1.TabIndex = 10;
            this.btnHelp1.Text = "Правила";
            this.btnHelp1.UseVisualStyleBackColor = false;
            // 
            // btnHome2
            // 
            this.btnHome2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(72)))), ((int)(((byte)(84)))));
            this.btnHome2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHome2.FlatAppearance.BorderSize = 0;
            this.btnHome2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHome2.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnHome2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(244)))), ((int)(((byte)(214)))));
            this.btnHome2.Location = new System.Drawing.Point(686, 435);
            this.btnHome2.Name = "btnHome2";
            this.btnHome2.Size = new System.Drawing.Size(142, 46);
            this.btnHome2.TabIndex = 11;
            this.btnHome2.Text = "В меню";
            this.btnHome2.UseVisualStyleBackColor = false;
            // 
            // startPanel
            // 
            this.startPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(46)))), ((int)(((byte)(58)))));
            this.startPanel.Controls.Add(this.startPanelTag);
            this.startPanel.Controls.Add(this.startPanelTitle);
            this.startPanel.Controls.Add(this.btnPlay3);
            this.startPanel.Controls.Add(this.btnHelp4);
            this.startPanel.Controls.Add(this.btnExit5);
            this.startPanel.Location = new System.Drawing.Point(260, 95);
            this.startPanel.Name = "startPanel";
            this.startPanel.Size = new System.Drawing.Size(440, 410);
            this.startPanel.TabIndex = 1;
            // 
            // startPanelTag
            // 
            this.startPanelTag.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(46)))), ((int)(((byte)(58)))));
            this.startPanelTag.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.startPanelTag.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(224)))), ((int)(((byte)(195)))));
            this.startPanelTag.Location = new System.Drawing.Point(10, 35);
            this.startPanelTag.Name = "startPanelTag";
            this.startPanelTag.Size = new System.Drawing.Size(420, 39);
            this.startPanelTag.TabIndex = 0;
            this.startPanelTag.Text = "ШАШКИ     /     6 × 6";
            this.startPanelTag.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // startPanelTitle
            // 
            this.startPanelTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(46)))), ((int)(((byte)(58)))));
            this.startPanelTitle.Font = new System.Drawing.Font("Georgia", 49F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.startPanelTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(244)))), ((int)(((byte)(214)))));
            this.startPanelTitle.Location = new System.Drawing.Point(5, 80);
            this.startPanelTitle.Name = "startPanelTitle";
            this.startPanelTitle.Size = new System.Drawing.Size(430, 72);
            this.startPanelTitle.TabIndex = 1;
            this.startPanelTitle.Text = "Две на край";
            this.startPanelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnPlay3
            // 
            this.btnPlay3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(208)))), ((int)(((byte)(130)))));
            this.btnPlay3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPlay3.FlatAppearance.BorderSize = 0;
            this.btnPlay3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPlay3.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnPlay3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(46)))), ((int)(((byte)(58)))));
            this.btnPlay3.Location = new System.Drawing.Point(70, 181);
            this.btnPlay3.Name = "btnPlay3";
            this.btnPlay3.Size = new System.Drawing.Size(300, 46);
            this.btnPlay3.TabIndex = 2;
            this.btnPlay3.Text = "Начать партию";
            this.btnPlay3.UseVisualStyleBackColor = false;
            // 
            // btnHelp4
            // 
            this.btnHelp4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(72)))), ((int)(((byte)(84)))));
            this.btnHelp4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHelp4.FlatAppearance.BorderSize = 0;
            this.btnHelp4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHelp4.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnHelp4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(244)))), ((int)(((byte)(214)))));
            this.btnHelp4.Location = new System.Drawing.Point(70, 243);
            this.btnHelp4.Name = "btnHelp4";
            this.btnHelp4.Size = new System.Drawing.Size(300, 46);
            this.btnHelp4.TabIndex = 3;
            this.btnHelp4.Text = "Правила";
            this.btnHelp4.UseVisualStyleBackColor = false;
            // 
            // btnExit5
            // 
            this.btnExit5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(72)))), ((int)(((byte)(84)))));
            this.btnExit5.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExit5.FlatAppearance.BorderSize = 0;
            this.btnExit5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit5.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnExit5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(244)))), ((int)(((byte)(214)))));
            this.btnExit5.Location = new System.Drawing.Point(70, 305);
            this.btnExit5.Name = "btnExit5";
            this.btnExit5.Size = new System.Drawing.Size(300, 46);
            this.btnExit5.TabIndex = 4;
            this.btnExit5.Text = "Выход";
            this.btnExit5.UseVisualStyleBackColor = false;
            // 
            // finish
            // 
            this.finish.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(46)))), ((int)(((byte)(58)))));
            this.finish.Controls.Add(this.finishTag);
            this.finish.Controls.Add(this.finishTitle);
            this.finish.Controls.Add(this.btnPlay9);
            this.finish.Controls.Add(this.btnHome10);
            this.finish.Location = new System.Drawing.Point(260, 95);
            this.finish.Name = "finish";
            this.finish.Size = new System.Drawing.Size(440, 410);
            this.finish.TabIndex = 3;
            // 
            // finishTag
            // 
            this.finishTag.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(46)))), ((int)(((byte)(58)))));
            this.finishTag.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.finishTag.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(142)))), ((int)(((byte)(224)))), ((int)(((byte)(195)))));
            this.finishTag.Location = new System.Drawing.Point(10, 35);
            this.finishTag.Name = "finishTag";
            this.finishTag.Size = new System.Drawing.Size(420, 39);
            this.finishTag.TabIndex = 0;
            this.finishTag.Text = "ИТОГ ПАРТИИ     /     2 : 1";
            this.finishTag.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // finishTitle
            // 
            this.finishTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(46)))), ((int)(((byte)(58)))));
            this.finishTitle.Font = new System.Drawing.Font("Georgia", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.finishTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(244)))), ((int)(((byte)(214)))));
            this.finishTitle.Location = new System.Drawing.Point(5, 80);
            this.finishTitle.Name = "finishTitle";
            this.finishTitle.Size = new System.Drawing.Size(430, 72);
            this.finishTitle.TabIndex = 1;
            this.finishTitle.Text = "Белые победили";
            this.finishTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnPlay9
            // 
            this.btnPlay9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(208)))), ((int)(((byte)(130)))));
            this.btnPlay9.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPlay9.FlatAppearance.BorderSize = 0;
            this.btnPlay9.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPlay9.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnPlay9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(46)))), ((int)(((byte)(58)))));
            this.btnPlay9.Location = new System.Drawing.Point(70, 181);
            this.btnPlay9.Name = "btnPlay9";
            this.btnPlay9.Size = new System.Drawing.Size(300, 46);
            this.btnPlay9.TabIndex = 2;
            this.btnPlay9.Text = "Новая партия";
            this.btnPlay9.UseVisualStyleBackColor = false;
            // 
            // btnHome10
            // 
            this.btnHome10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(72)))), ((int)(((byte)(84)))));
            this.btnHome10.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHome10.FlatAppearance.BorderSize = 0;
            this.btnHome10.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHome10.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnHome10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(244)))), ((int)(((byte)(214)))));
            this.btnHome10.Location = new System.Drawing.Point(70, 243);
            this.btnHome10.Name = "btnHome10";
            this.btnHome10.Size = new System.Drawing.Size(300, 46);
            this.btnHome10.TabIndex = 3;
            this.btnHome10.Text = "В меню";
            this.btnHome10.UseVisualStyleBackColor = false;
            // 
            // rules
            // 
            this.rules.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(46)))), ((int)(((byte)(58)))));
            this.rules.Controls.Add(this.rulesTitle);
            this.rules.Controls.Add(this.rule0);
            this.rules.Controls.Add(this.rule1);
            this.rules.Controls.Add(this.rule2);
            this.rules.Controls.Add(this.rule3);
            this.rules.Controls.Add(this.rule4);
            this.rules.Controls.Add(this.rule5);
            this.rules.Controls.Add(this.rule6);
            this.rules.Controls.Add(this.rule7);
            this.rules.Controls.Add(this.rule8);
            this.rules.Controls.Add(this.btnBack11);
            this.rules.Location = new System.Drawing.Point(120, 40);
            this.rules.Name = "rules";
            this.rules.Size = new System.Drawing.Size(720, 520);
            this.rules.TabIndex = 4;
            // 
            // rulesTitle
            // 
            this.rulesTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(46)))), ((int)(((byte)(58)))));
            this.rulesTitle.Font = new System.Drawing.Font("Georgia", 33F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.rulesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(208)))), ((int)(((byte)(130)))));
            this.rulesTitle.Location = new System.Drawing.Point(0, 12);
            this.rulesTitle.Name = "rulesTitle";
            this.rulesTitle.Size = new System.Drawing.Size(720, 66);
            this.rulesTitle.TabIndex = 0;
            this.rulesTitle.Text = "Правила партии";
            this.rulesTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // rule0
            // 
            this.rule0.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(46)))), ((int)(((byte)(58)))));
            this.rule0.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.rule0.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(244)))), ((int)(((byte)(214)))));
            this.rule0.Location = new System.Drawing.Point(12, 82);
            this.rule0.Name = "rule0";
            this.rule0.Size = new System.Drawing.Size(696, 35);
            this.rule0.TabIndex = 1;
            this.rule0.Text = "У каждого по шесть шашек. Белые ходят первыми.";
            this.rule0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // rule1
            // 
            this.rule1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(46)))), ((int)(((byte)(58)))));
            this.rule1.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.rule1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(244)))), ((int)(((byte)(214)))));
            this.rule1.Location = new System.Drawing.Point(12, 119);
            this.rule1.Name = "rule1";
            this.rule1.Size = new System.Drawing.Size(696, 35);
            this.rule1.TabIndex = 2;
            this.rule1.Text = "Ходите на свободную клетку по диагонали вперёд.";
            this.rule1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // rule2
            // 
            this.rule2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(46)))), ((int)(((byte)(58)))));
            this.rule2.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.rule2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(244)))), ((int)(((byte)(214)))));
            this.rule2.Location = new System.Drawing.Point(12, 156);
            this.rule2.Name = "rule2";
            this.rule2.Size = new System.Drawing.Size(696, 35);
            this.rule2.TabIndex = 3;
            this.rule2.Text = "Если можно бить, перепрыгните через шашку соперника.";
            this.rule2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // rule3
            // 
            this.rule3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(46)))), ((int)(((byte)(58)))));
            this.rule3.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.rule3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(244)))), ((int)(((byte)(214)))));
            this.rule3.Location = new System.Drawing.Point(12, 193);
            this.rule3.Name = "rule3";
            this.rule3.Size = new System.Drawing.Size(696, 35);
            this.rule3.TabIndex = 4;
            this.rule3.Text = "Взятие только вперёд. Один прыжок за ход. Дамок нет.";
            this.rule3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // rule4
            // 
            this.rule4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(46)))), ((int)(((byte)(58)))));
            this.rule4.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.rule4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(244)))), ((int)(((byte)(214)))));
            this.rule4.Location = new System.Drawing.Point(12, 230);
            this.rule4.Name = "rule4";
            this.rule4.Size = new System.Drawing.Size(696, 35);
            this.rule4.TabIndex = 5;
            this.rule4.Text = "На дальнем краю шашка снимается и приносит очко.";
            this.rule4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // rule5
            // 
            this.rule5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(46)))), ((int)(((byte)(58)))));
            this.rule5.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.rule5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(244)))), ((int)(((byte)(214)))));
            this.rule5.Location = new System.Drawing.Point(12, 267);
            this.rule5.Name = "rule5";
            this.rule5.Size = new System.Drawing.Size(696, 35);
            this.rule5.TabIndex = 6;
            this.rule5.Text = "Побеждает тот, кто первым набрал два очка.";
            this.rule5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // rule6
            // 
            this.rule6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(46)))), ((int)(((byte)(58)))));
            this.rule6.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.rule6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(244)))), ((int)(((byte)(214)))));
            this.rule6.Location = new System.Drawing.Point(12, 304);
            this.rule6.Name = "rule6";
            this.rule6.Size = new System.Drawing.Size(696, 35);
            this.rule6.TabIndex = 7;
            this.rule6.Text = "Нет ходов или не хватает шашек для победы — проигрыш.";
            this.rule6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // rule7
            // 
            this.rule7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(46)))), ((int)(((byte)(58)))));
            this.rule7.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.rule7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(244)))), ((int)(((byte)(214)))));
            this.rule7.Location = new System.Drawing.Point(12, 341);
            this.rule7.Name = "rule7";
            this.rule7.Size = new System.Drawing.Size(696, 35);
            this.rule7.TabIndex = 8;
            this.rule7.Text = "Если шашек не хватает обоим, объявляется ничья.";
            this.rule7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // rule8
            // 
            this.rule8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(46)))), ((int)(((byte)(58)))));
            this.rule8.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.rule8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(244)))), ((int)(((byte)(214)))));
            this.rule8.Location = new System.Drawing.Point(12, 378);
            this.rule8.Name = "rule8";
            this.rule8.Size = new System.Drawing.Size(696, 35);
            this.rule8.TabIndex = 9;
            this.rule8.Text = "По 15 ходов без взятий и зачётов у каждого — тоже ничья.";
            this.rule8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnBack11
            // 
            this.btnBack11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(208)))), ((int)(((byte)(130)))));
            this.btnBack11.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBack11.FlatAppearance.BorderSize = 0;
            this.btnBack11.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack11.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.btnBack11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(16)))), ((int)(((byte)(46)))), ((int)(((byte)(58)))));
            this.btnBack11.Location = new System.Drawing.Point(230, 443);
            this.btnBack11.Name = "btnBack11";
            this.btnBack11.Size = new System.Drawing.Size(260, 46);
            this.btnBack11.TabIndex = 10;
            this.btnBack11.Text = "Назад";
            this.btnBack11.UseVisualStyleBackColor = false;
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(960, 600);
            this.Controls.Add(this.game);
            this.Controls.Add(this.startPanel);
            this.Controls.Add(this.finish);
            this.Controls.Add(this.rules);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Две на край";
            this.game.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.board)).EndInit();
            this.startPanel.ResumeLayout(false);
            this.finish.ResumeLayout(false);
            this.rules.ResumeLayout(false);
            this.ResumeLayout(false);

 }
 }
}
