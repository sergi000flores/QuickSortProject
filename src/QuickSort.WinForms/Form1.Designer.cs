#nullable disable
namespace QuickSort.WinForms
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pnlTop = new Panel();
            lblTipo = new Label();
            flowTipos = new FlowLayoutPanel();
            rbInt = new RadioButton();
            rbDouble = new RadioButton();
            rbChar = new RadioButton();
            rbString = new RadioButton();
            lblOrden = new Label();
            flowOrden = new FlowLayoutPanel();
            rbAsc = new RadioButton();
            rbDesc = new RadioButton();
            lblPivote = new Label();
            flowPivote = new FlowLayoutPanel();
            rbPivFirst = new RadioButton();
            rbPivLast = new RadioButton();
            rbPivRandom = new RadioButton();
            rbPivMedian = new RadioButton();
            lblCantidad = new Label();
            nudCount = new NumericUpDown();
            btnGenerate = new Button();
            btnLoad = new Button();
            lblManual = new Label();
            txtManual = new TextBox();
            btnManual = new Button();
            lblHint = new Label();
            tabMain = new TabControl();
            tabStep = new TabPage();
            arrayPanel = new ArrayPanel();
            legend = new LegendPanel();
            lblStepTitle = new Label();
            lstSteps = new ListBox();
            pnlMessage = new Panel();
            lblMessage = new Label();
            lblHeadline = new Label();
            pnlControls = new Panel();
            btnFirst = new Button();
            btnPrev = new Button();
            btnPlay = new Button();
            btnNext = new Button();
            btnLast = new Button();
            lblSpeed = new Label();
            trackSpeed = new TrackBar();
            btnResult = new Button();
            lblCounter = new Label();
            tabFinal = new TabPage();
            tlpFinal = new TableLayoutPanel();
            lblMetrics = new Label();
            lblOriginal = new Label();
            lblSorted = new Label();
            txtOriginal = new TextBox();
            txtSorted = new TextBox();
            lblCompare = new Label();
            lvCompare = new ListView();
            colName = new ColumnHeader();
            colComps = new ColumnHeader();
            colSwaps = new ColumnHeader();
            colTime = new ColumnHeader();
            lblBest = new Label();
            timerPlay = new System.Windows.Forms.Timer(components);
            openFileDialog = new OpenFileDialog();
            pnlTop.SuspendLayout();
            flowTipos.SuspendLayout();
            flowOrden.SuspendLayout();
            flowPivote.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCount).BeginInit();
            tabMain.SuspendLayout();
            tabStep.SuspendLayout();
            pnlMessage.SuspendLayout();
            pnlControls.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trackSpeed).BeginInit();
            tabFinal.SuspendLayout();
            tlpFinal.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.FromArgb(232, 228, 218);
            pnlTop.Controls.Add(lblTipo);
            pnlTop.Controls.Add(flowTipos);
            pnlTop.Controls.Add(lblOrden);
            pnlTop.Controls.Add(flowOrden);
            pnlTop.Controls.Add(lblPivote);
            pnlTop.Controls.Add(flowPivote);
            pnlTop.Controls.Add(lblCantidad);
            pnlTop.Controls.Add(nudCount);
            pnlTop.Controls.Add(btnGenerate);
            pnlTop.Controls.Add(btnLoad);
            pnlTop.Controls.Add(lblManual);
            pnlTop.Controls.Add(txtManual);
            pnlTop.Controls.Add(btnManual);
            pnlTop.Controls.Add(lblHint);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(1180, 219);
            pnlTop.TabIndex = 0;
            // 
            // lblTipo
            // 
            lblTipo.AutoSize = true;
            lblTipo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTipo.Location = new Point(12, 16);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(99, 19);
            lblTipo.TabIndex = 0;
            lblTipo.Text = "Tipo de dato:";
            // 
            // flowTipos
            // 
            flowTipos.Controls.Add(rbInt);
            flowTipos.Controls.Add(rbDouble);
            flowTipos.Controls.Add(rbChar);
            flowTipos.Controls.Add(rbString);
            flowTipos.Location = new Point(112, 8);
            flowTipos.Name = "flowTipos";
            flowTipos.Size = new Size(640, 42);
            flowTipos.TabIndex = 1;
            flowTipos.WrapContents = false;
            // 
            // rbInt
            // 
            rbInt.Appearance = Appearance.Button;
            rbInt.Checked = true;
            rbInt.Location = new Point(3, 3);
            rbInt.Name = "rbInt";
            rbInt.Size = new Size(150, 34);
            rbInt.TabIndex = 0;
            rbInt.TabStop = true;
            rbInt.Text = "Enteros (int)";
            rbInt.TextAlign = ContentAlignment.MiddleCenter;
            rbInt.CheckedChanged += TypeRadio_CheckedChanged;
            // 
            // rbDouble
            // 
            rbDouble.Appearance = Appearance.Button;
            rbDouble.Location = new Point(159, 3);
            rbDouble.Name = "rbDouble";
            rbDouble.Size = new Size(150, 34);
            rbDouble.TabIndex = 1;
            rbDouble.Text = "Decimales (double)";
            rbDouble.TextAlign = ContentAlignment.MiddleCenter;
            rbDouble.CheckedChanged += TypeRadio_CheckedChanged;
            // 
            // rbChar
            // 
            rbChar.Appearance = Appearance.Button;
            rbChar.Location = new Point(315, 3);
            rbChar.Name = "rbChar";
            rbChar.Size = new Size(150, 34);
            rbChar.TabIndex = 2;
            rbChar.Text = "Caracteres (char)";
            rbChar.TextAlign = ContentAlignment.MiddleCenter;
            rbChar.CheckedChanged += TypeRadio_CheckedChanged;
            // 
            // rbString
            // 
            rbString.Appearance = Appearance.Button;
            rbString.Location = new Point(471, 3);
            rbString.Name = "rbString";
            rbString.Size = new Size(150, 34);
            rbString.TabIndex = 3;
            rbString.Text = "Texto (string)";
            rbString.TextAlign = ContentAlignment.MiddleCenter;
            rbString.CheckedChanged += TypeRadio_CheckedChanged;
            // 
            // lblOrden
            // 
            lblOrden.AutoSize = true;
            lblOrden.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblOrden.Location = new Point(12, 105);
            lblOrden.Name = "lblOrden";
            lblOrden.Size = new Size(55, 19);
            lblOrden.TabIndex = 4;
            lblOrden.Text = "Orden:";
            // 
            // flowOrden
            // 
            flowOrden.Controls.Add(rbAsc);
            flowOrden.Controls.Add(rbDesc);
            flowOrden.Location = new Point(112, 95);
            flowOrden.Name = "flowOrden";
            flowOrden.Size = new Size(202, 42);
            flowOrden.TabIndex = 5;
            flowOrden.WrapContents = false;
            // 
            // rbAsc
            // 
            rbAsc.Appearance = Appearance.Button;
            rbAsc.Checked = true;
            rbAsc.Location = new Point(3, 3);
            rbAsc.Name = "rbAsc";
            rbAsc.Size = new Size(92, 34);
            rbAsc.TabIndex = 0;
            rbAsc.TabStop = true;
            rbAsc.Text = "Ascendente";
            rbAsc.TextAlign = ContentAlignment.MiddleCenter;
            rbAsc.CheckedChanged += OrderRadio_CheckedChanged;
            // 
            // rbDesc
            // 
            rbDesc.Appearance = Appearance.Button;
            rbDesc.Location = new Point(101, 3);
            rbDesc.Name = "rbDesc";
            rbDesc.Size = new Size(98, 34);
            rbDesc.TabIndex = 1;
            rbDesc.Text = "Descendente";
            rbDesc.TextAlign = ContentAlignment.MiddleCenter;
            rbDesc.CheckedChanged += OrderRadio_CheckedChanged;
            // 
            // lblPivote
            // 
            lblPivote.AutoSize = true;
            lblPivote.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPivote.Location = new Point(12, 60);
            lblPivote.Name = "lblPivote";
            lblPivote.Size = new Size(56, 19);
            lblPivote.TabIndex = 2;
            lblPivote.Text = "Pivote:";
            // 
            // flowPivote
            // 
            flowPivote.Controls.Add(rbPivFirst);
            flowPivote.Controls.Add(rbPivLast);
            flowPivote.Controls.Add(rbPivRandom);
            flowPivote.Controls.Add(rbPivMedian);
            flowPivote.Location = new Point(112, 51);
            flowPivote.Name = "flowPivote";
            flowPivote.Size = new Size(648, 42);
            flowPivote.TabIndex = 3;
            flowPivote.WrapContents = false;
            // 
            // rbPivFirst
            // 
            rbPivFirst.Appearance = Appearance.Button;
            rbPivFirst.Location = new Point(3, 3);
            rbPivFirst.Name = "rbPivFirst";
            rbPivFirst.Size = new Size(154, 34);
            rbPivFirst.TabIndex = 0;
            rbPivFirst.Text = "Primer elemento";
            rbPivFirst.TextAlign = ContentAlignment.MiddleCenter;
            rbPivFirst.CheckedChanged += PivotRadio_CheckedChanged;
            // 
            // rbPivLast
            // 
            rbPivLast.Appearance = Appearance.Button;
            rbPivLast.Checked = true;
            rbPivLast.Location = new Point(163, 3);
            rbPivLast.Name = "rbPivLast";
            rbPivLast.Size = new Size(154, 34);
            rbPivLast.TabIndex = 1;
            rbPivLast.TabStop = true;
            rbPivLast.Text = "Último elemento";
            rbPivLast.TextAlign = ContentAlignment.MiddleCenter;
            rbPivLast.CheckedChanged += PivotRadio_CheckedChanged;
            // 
            // rbPivRandom
            // 
            rbPivRandom.Appearance = Appearance.Button;
            rbPivRandom.Location = new Point(323, 3);
            rbPivRandom.Name = "rbPivRandom";
            rbPivRandom.Size = new Size(154, 34);
            rbPivRandom.TabIndex = 2;
            rbPivRandom.Text = "Selección aleatoria";
            rbPivRandom.TextAlign = ContentAlignment.MiddleCenter;
            rbPivRandom.CheckedChanged += PivotRadio_CheckedChanged;
            // 
            // rbPivMedian
            // 
            rbPivMedian.Appearance = Appearance.Button;
            rbPivMedian.Location = new Point(483, 3);
            rbPivMedian.Name = "rbPivMedian";
            rbPivMedian.Size = new Size(154, 34);
            rbPivMedian.TabIndex = 3;
            rbPivMedian.Text = "Mediana de tres";
            rbPivMedian.TextAlign = ContentAlignment.MiddleCenter;
            rbPivMedian.CheckedChanged += PivotRadio_CheckedChanged;
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCantidad.Location = new Point(326, 105);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(73, 19);
            lblCantidad.TabIndex = 6;
            lblCantidad.Text = "Cantidad:";
            // 
            // nudCount
            // 
            nudCount.Location = new Point(402, 102);
            nudCount.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudCount.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            nudCount.Name = "nudCount";
            nudCount.Size = new Size(64, 25);
            nudCount.TabIndex = 7;
            nudCount.Value = new decimal(new int[] { 8, 0, 0, 0 });
            // 
            // btnGenerate
            // 
            btnGenerate.Location = new Point(474, 98);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(137, 36);
            btnGenerate.TabIndex = 8;
            btnGenerate.Text = "Generar aleatoria";
            btnGenerate.UseVisualStyleBackColor = true;
            btnGenerate.Click += btnGenerate_Click;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(617, 98);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(145, 36);
            btnLoad.TabIndex = 9;
            btnLoad.Text = "Cargar archivo...";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // lblManual
            // 
            lblManual.AutoSize = true;
            lblManual.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblManual.Location = new Point(12, 148);
            lblManual.Name = "lblManual";
            lblManual.Size = new Size(77, 19);
            lblManual.TabIndex = 10;
            lblManual.Text = "Mis datos:";
            // 
            // txtManual
            // 
            txtManual.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtManual.Location = new Point(112, 145);
            txtManual.Name = "txtManual";
            txtManual.Size = new Size(912, 25);
            txtManual.TabIndex = 11;
            // 
            // btnManual
            // 
            btnManual.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnManual.Location = new Point(1034, 141);
            btnManual.Name = "btnManual";
            btnManual.Size = new Size(130, 36);
            btnManual.TabIndex = 12;
            btnManual.Text = "Usar";
            btnManual.UseVisualStyleBackColor = true;
            btnManual.Click += btnManual_Click;
            // 
            // lblHint
            // 
            lblHint.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblHint.ForeColor = Color.FromArgb(91, 100, 112);
            lblHint.Location = new Point(12, 180);
            lblHint.Name = "lblHint";
            lblHint.Size = new Size(1156, 36);
            lblHint.TabIndex = 13;
            // 
            // tabMain
            // 
            tabMain.Controls.Add(tabStep);
            tabMain.Controls.Add(tabFinal);
            tabMain.Dock = DockStyle.Fill;
            tabMain.Font = new Font("Segoe UI", 11F);
            tabMain.Location = new Point(0, 219);
            tabMain.Name = "tabMain";
            tabMain.SelectedIndex = 0;
            tabMain.Size = new Size(1180, 530);
            tabMain.TabIndex = 1;
            // 
            // tabStep
            // 
            tabStep.Controls.Add(arrayPanel);
            tabStep.Controls.Add(lstSteps);
            tabStep.Controls.Add(legend);
            tabStep.Controls.Add(lblStepTitle);
            tabStep.Controls.Add(pnlMessage);
            tabStep.Controls.Add(pnlControls);
            tabStep.Location = new Point(4, 29);
            tabStep.Name = "tabStep";
            tabStep.Size = new Size(1172, 716);
            tabStep.TabIndex = 0;
            tabStep.Text = "Paso a paso";
            tabStep.UseVisualStyleBackColor = true;
            // 
            // arrayPanel
            // 
            arrayPanel.AutoScroll = true;
            arrayPanel.AutoScrollMinSize = new Size(0, 40);
            arrayPanel.BackColor = Color.FromArgb(246, 244, 239);
            arrayPanel.Dock = DockStyle.Fill;
            arrayPanel.Location = new Point(0, 82);
            arrayPanel.Name = "arrayPanel";
            arrayPanel.Size = new Size(870, 394);
            arrayPanel.TabIndex = 0;
            arrayPanel.Paint += arrayPanel_Paint;
            // 
            // legend
            // 
            legend.BackColor = Color.FromArgb(246, 244, 239);
            legend.Dock = DockStyle.Top;
            legend.Font = new Font("Segoe UI", 10F);
            legend.Location = new Point(0, 48);
            legend.Name = "legend";
            legend.Size = new Size(870, 34);
            legend.TabIndex = 1;
            // 
            // lblStepTitle
            // 
            lblStepTitle.BackColor = Color.FromArgb(246, 244, 239);
            lblStepTitle.Dock = DockStyle.Top;
            lblStepTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblStepTitle.Location = new Point(0, 0);
            lblStepTitle.Name = "lblStepTitle";
            lblStepTitle.Padding = new Padding(12, 0, 0, 0);
            lblStepTitle.Size = new Size(870, 48);
            lblStepTitle.TabIndex = 2;
            lblStepTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lstSteps
            // 
            lstSteps.Dock = DockStyle.Right;
            lstSteps.Font = new Font("Segoe UI", 10F);
            lstSteps.FormattingEnabled = true;
            lstSteps.IntegralHeight = false;
            lstSteps.Location = new Point(870, 0);
            lstSteps.Name = "lstSteps";
            lstSteps.Size = new Size(302, 476);
            lstSteps.TabIndex = 3;
            lstSteps.SelectedIndexChanged += lstSteps_SelectedIndexChanged;
            // 
            // pnlMessage
            // 
            pnlMessage.BackColor = Color.FromArgb(255, 253, 248);
            pnlMessage.Controls.Add(lblMessage);
            pnlMessage.Controls.Add(lblHeadline);
            pnlMessage.Dock = DockStyle.Bottom;
            pnlMessage.Location = new Point(0, 476);
            pnlMessage.Name = "pnlMessage";
            pnlMessage.Padding = new Padding(14, 8, 14, 8);
            pnlMessage.Size = new Size(1172, 110);
            pnlMessage.TabIndex = 4;
            // 
            // lblMessage
            // 
            lblMessage.Dock = DockStyle.Fill;
            lblMessage.Font = new Font("Segoe UI", 12F);
            lblMessage.Location = new Point(14, 52);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(1144, 80);
            lblMessage.TabIndex = 0;
            // 
            // lblHeadline
            // 
            lblHeadline.Dock = DockStyle.Top;
            lblHeadline.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblHeadline.ForeColor = Color.FromArgb(217, 102, 31);
            lblHeadline.Location = new Point(14, 8);
            lblHeadline.Name = "lblHeadline";
            lblHeadline.Size = new Size(1144, 44);
            lblHeadline.TabIndex = 1;
            // 
            // pnlControls
            // 
            pnlControls.Controls.Add(btnFirst);
            pnlControls.Controls.Add(btnPrev);
            pnlControls.Controls.Add(btnPlay);
            pnlControls.Controls.Add(btnNext);
            pnlControls.Controls.Add(btnLast);
            pnlControls.Controls.Add(lblSpeed);
            pnlControls.Controls.Add(trackSpeed);
            pnlControls.Controls.Add(btnResult);
            pnlControls.Controls.Add(lblCounter);
            pnlControls.Dock = DockStyle.Bottom;
            pnlControls.Location = new Point(0, 616);
            pnlControls.Name = "pnlControls";
            pnlControls.Size = new Size(1172, 88);
            pnlControls.TabIndex = 5;
            // 
            // btnFirst
            // 
            btnFirst.Location = new Point(12, 10);
            btnFirst.Name = "btnFirst";
            btnFirst.Size = new Size(90, 42);
            btnFirst.TabIndex = 0;
            btnFirst.Text = "Inicio";
            btnFirst.UseVisualStyleBackColor = true;
            btnFirst.Click += btnFirst_Click;
            // 
            // btnPrev
            // 
            btnPrev.Location = new Point(108, 10);
            btnPrev.Name = "btnPrev";
            btnPrev.Size = new Size(110, 42);
            btnPrev.TabIndex = 1;
            btnPrev.Text = "< Anterior";
            btnPrev.UseVisualStyleBackColor = true;
            btnPrev.Click += btnPrev_Click;
            // 
            // btnPlay
            // 
            btnPlay.Location = new Point(224, 10);
            btnPlay.Name = "btnPlay";
            btnPlay.Size = new Size(130, 42);
            btnPlay.TabIndex = 2;
            btnPlay.Text = "Reproducir";
            btnPlay.UseVisualStyleBackColor = true;
            btnPlay.Click += btnPlay_Click;
            // 
            // btnNext
            // 
            btnNext.Location = new Point(360, 10);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(110, 42);
            btnNext.TabIndex = 3;
            btnNext.Text = "Siguiente >";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += btnNext_Click;
            // 
            // btnLast
            // 
            btnLast.Location = new Point(476, 10);
            btnLast.Name = "btnLast";
            btnLast.Size = new Size(90, 42);
            btnLast.TabIndex = 4;
            btnLast.Text = "Final";
            btnLast.UseVisualStyleBackColor = true;
            btnLast.Click += btnLast_Click;
            // 
            // lblSpeed
            // 
            lblSpeed.AutoSize = true;
            lblSpeed.Location = new Point(12, 60);
            lblSpeed.Name = "lblSpeed";
            lblSpeed.Size = new Size(78, 20);
            lblSpeed.TabIndex = 5;
            lblSpeed.Text = "Velocidad:";
            // 
            // trackSpeed
            // 
            trackSpeed.AutoSize = false;
            trackSpeed.Location = new Point(100, 53);
            trackSpeed.Minimum = 1;
            trackSpeed.Name = "trackSpeed";
            trackSpeed.Size = new Size(150, 34);
            trackSpeed.TabIndex = 6;
            trackSpeed.Value = 5;
            trackSpeed.Scroll += trackSpeed_Scroll;
            // 
            // btnResult
            // 
            btnResult.Location = new Point(580, 10);
            btnResult.Name = "btnResult";
            btnResult.Size = new Size(174, 42);
            btnResult.TabIndex = 7;
            btnResult.Text = "Ver resultado";
            btnResult.UseVisualStyleBackColor = true;
            btnResult.Click += btnResult_Click;
            // 
            // lblCounter
            // 
            lblCounter.AutoSize = true;
            lblCounter.Location = new Point(265, 60);
            lblCounter.Name = "lblCounter";
            lblCounter.Size = new Size(0, 20);
            lblCounter.TabIndex = 8;
            // 
            // tabFinal
            // 
            tabFinal.AutoScroll = true;
            tabFinal.Controls.Add(tlpFinal);
            tabFinal.Location = new Point(4, 29);
            tabFinal.Name = "tabFinal";
            tabFinal.Size = new Size(1172, 716);
            tabFinal.TabIndex = 1;
            tabFinal.Text = "Resultado y métricas";
            tabFinal.UseVisualStyleBackColor = true;
            // 
            // tlpFinal
            // 
            tlpFinal.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tlpFinal.ColumnCount = 2;
            tlpFinal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpFinal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpFinal.Controls.Add(lblMetrics, 0, 0);
            tlpFinal.Controls.Add(lblOriginal, 0, 1);
            tlpFinal.Controls.Add(lblSorted, 1, 1);
            tlpFinal.Controls.Add(txtOriginal, 0, 2);
            tlpFinal.Controls.Add(txtSorted, 1, 2);
            tlpFinal.Controls.Add(lblCompare, 0, 3);
            tlpFinal.Controls.Add(lvCompare, 0, 4);
            tlpFinal.Controls.Add(lblBest, 0, 5);
            tlpFinal.Location = new Point(0, 0);
            tlpFinal.Name = "tlpFinal";
            tlpFinal.RowCount = 6;
            tlpFinal.RowStyles.Add(new RowStyle(SizeType.Absolute, 130F));
            tlpFinal.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            tlpFinal.RowStyles.Add(new RowStyle(SizeType.Absolute, 190F));
            tlpFinal.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpFinal.RowStyles.Add(new RowStyle(SizeType.Absolute, 170F));
            tlpFinal.RowStyles.Add(new RowStyle(SizeType.Absolute, 90F));
            tlpFinal.Size = new Size(1133, 652);
            tlpFinal.TabIndex = 0;
            // 
            // lblMetrics
            // 
            tlpFinal.SetColumnSpan(lblMetrics, 2);
            lblMetrics.Dock = DockStyle.Fill;
            lblMetrics.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblMetrics.Location = new Point(3, 0);
            lblMetrics.Name = "lblMetrics";
            lblMetrics.Padding = new Padding(10, 6, 0, 0);
            lblMetrics.Size = new Size(1127, 130);
            lblMetrics.TabIndex = 0;
            // 
            // lblOriginal
            // 
            lblOriginal.Dock = DockStyle.Fill;
            lblOriginal.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblOriginal.Location = new Point(3, 130);
            lblOriginal.Name = "lblOriginal";
            lblOriginal.Padding = new Padding(10, 6, 0, 0);
            lblOriginal.Size = new Size(560, 32);
            lblOriginal.TabIndex = 1;
            lblOriginal.Text = "Lista original";
            // 
            // lblSorted
            // 
            lblSorted.Dock = DockStyle.Fill;
            lblSorted.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblSorted.Location = new Point(569, 130);
            lblSorted.Name = "lblSorted";
            lblSorted.Padding = new Padding(10, 6, 0, 0);
            lblSorted.Size = new Size(561, 32);
            lblSorted.TabIndex = 2;
            lblSorted.Text = "Lista ordenada con Quicksort";
            // 
            // txtOriginal
            // 
            txtOriginal.BackColor = Color.FromArgb(255, 253, 248);
            txtOriginal.Dock = DockStyle.Fill;
            txtOriginal.Font = new Font("Consolas", 11F);
            txtOriginal.Location = new Point(3, 165);
            txtOriginal.Multiline = true;
            txtOriginal.Name = "txtOriginal";
            txtOriginal.ReadOnly = true;
            txtOriginal.ScrollBars = ScrollBars.Vertical;
            txtOriginal.Size = new Size(560, 184);
            txtOriginal.TabIndex = 3;
            // 
            // txtSorted
            // 
            txtSorted.BackColor = Color.FromArgb(255, 253, 248);
            txtSorted.Dock = DockStyle.Fill;
            txtSorted.Font = new Font("Consolas", 11F);
            txtSorted.Location = new Point(569, 165);
            txtSorted.Multiline = true;
            txtSorted.Name = "txtSorted";
            txtSorted.ReadOnly = true;
            txtSorted.ScrollBars = ScrollBars.Vertical;
            txtSorted.Size = new Size(561, 184);
            txtSorted.TabIndex = 4;
            // 
            // lblCompare
            // 
            tlpFinal.SetColumnSpan(lblCompare, 2);
            lblCompare.Dock = DockStyle.Fill;
            lblCompare.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblCompare.Location = new Point(3, 352);
            lblCompare.Name = "lblCompare";
            lblCompare.Padding = new Padding(10, 12, 0, 0);
            lblCompare.Size = new Size(1127, 40);
            lblCompare.TabIndex = 5;
            lblCompare.Text = "Misma lista con las 4 estrategias de pivote (gana la que hace menos comparaciones)";
            // 
            // lvCompare
            // 
            lvCompare.Columns.AddRange(new ColumnHeader[] { colName, colComps, colSwaps, colTime });
            tlpFinal.SetColumnSpan(lvCompare, 2);
            lvCompare.Dock = DockStyle.Fill;
            lvCompare.Font = new Font("Segoe UI", 11F);
            lvCompare.FullRowSelect = true;
            lvCompare.GridLines = true;
            lvCompare.Location = new Point(3, 395);
            lvCompare.Name = "lvCompare";
            lvCompare.Size = new Size(1127, 164);
            lvCompare.TabIndex = 6;
            lvCompare.UseCompatibleStateImageBehavior = false;
            lvCompare.View = View.Details;
            // 
            // colName
            // 
            colName.Text = "Estrategia de pivote";
            colName.Width = 430;
            // 
            // colComps
            // 
            colComps.Text = "Comparaciones";
            colComps.Width = 170;
            // 
            // colSwaps
            // 
            colSwaps.Text = "Intercambios";
            colSwaps.Width = 170;
            // 
            // colTime
            // 
            colTime.Text = "Tiempo (ms)";
            colTime.Width = 170;
            // 
            // lblBest
            // 
            tlpFinal.SetColumnSpan(lblBest, 2);
            lblBest.Dock = DockStyle.Fill;
            lblBest.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblBest.ForeColor = Color.FromArgb(63, 125, 88);
            lblBest.Location = new Point(3, 562);
            lblBest.Name = "lblBest";
            lblBest.Padding = new Padding(10, 8, 0, 0);
            lblBest.Size = new Size(1127, 90);
            lblBest.TabIndex = 7;
            // 
            // timerPlay
            // 
            timerPlay.Interval = 850;
            timerPlay.Tick += timerPlay_Tick;
            // 
            // openFileDialog
            // 
            openFileDialog.Filter = "Texto o CSV (*.txt;*.csv)|*.txt;*.csv|Todos los archivos (*.*)|*.*";
            openFileDialog.Title = "Cargar conjunto de datos";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1180, 749);
            Controls.Add(tabMain);
            Controls.Add(pnlTop);
            Font = new Font("Segoe UI", 10F);
            MinimumSize = new Size(800, 700);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quicksort - Análisis y benchmarking (TecNM Campus Monclova)";
            Load += Form1_Load;
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            flowTipos.ResumeLayout(false);
            flowOrden.ResumeLayout(false);
            flowPivote.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudCount).EndInit();
            tabMain.ResumeLayout(false);
            tabStep.ResumeLayout(false);
            pnlMessage.ResumeLayout(false);
            pnlControls.ResumeLayout(false);
            pnlControls.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trackSpeed).EndInit();
            tabFinal.ResumeLayout(false);
            tlpFinal.ResumeLayout(false);
            tlpFinal.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.FlowLayoutPanel flowTipos;
        private System.Windows.Forms.RadioButton rbInt;
        private System.Windows.Forms.RadioButton rbDouble;
        private System.Windows.Forms.RadioButton rbChar;
        private System.Windows.Forms.RadioButton rbString;
        private System.Windows.Forms.Label lblOrden;
        private System.Windows.Forms.FlowLayoutPanel flowOrden;
        private System.Windows.Forms.RadioButton rbAsc;
        private System.Windows.Forms.RadioButton rbDesc;
        private System.Windows.Forms.Label lblPivote;
        private System.Windows.Forms.FlowLayoutPanel flowPivote;
        private System.Windows.Forms.RadioButton rbPivFirst;
        private System.Windows.Forms.RadioButton rbPivLast;
        private System.Windows.Forms.RadioButton rbPivRandom;
        private System.Windows.Forms.RadioButton rbPivMedian;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.NumericUpDown nudCount;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Label lblManual;
        private System.Windows.Forms.TextBox txtManual;
        private System.Windows.Forms.Button btnManual;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tabStep;
        private QuickSort.WinForms.ArrayPanel arrayPanel;
        private QuickSort.WinForms.LegendPanel legend;
        private System.Windows.Forms.Label lblStepTitle;
        private System.Windows.Forms.ListBox lstSteps;
        private System.Windows.Forms.Panel pnlMessage;
        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.Label lblHeadline;
        private System.Windows.Forms.Panel pnlControls;
        private System.Windows.Forms.Button btnFirst;
        private System.Windows.Forms.Button btnPrev;
        private System.Windows.Forms.Button btnPlay;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Button btnLast;
        private System.Windows.Forms.Label lblSpeed;
        private System.Windows.Forms.TrackBar trackSpeed;
        private System.Windows.Forms.Button btnResult;
        private System.Windows.Forms.Label lblCounter;
        private System.Windows.Forms.TabPage tabFinal;
        private System.Windows.Forms.TableLayoutPanel tlpFinal;
        private System.Windows.Forms.Label lblMetrics;
        private System.Windows.Forms.Label lblOriginal;
        private System.Windows.Forms.Label lblSorted;
        private System.Windows.Forms.TextBox txtOriginal;
        private System.Windows.Forms.TextBox txtSorted;
        private System.Windows.Forms.Label lblCompare;
        private System.Windows.Forms.ListView lvCompare;
        private System.Windows.Forms.ColumnHeader colName;
        private System.Windows.Forms.ColumnHeader colComps;
        private System.Windows.Forms.ColumnHeader colSwaps;
        private System.Windows.Forms.ColumnHeader colTime;
        private System.Windows.Forms.Label lblBest;
        private System.Windows.Forms.Timer timerPlay;
        private System.Windows.Forms.OpenFileDialog openFileDialog;
    }
}
