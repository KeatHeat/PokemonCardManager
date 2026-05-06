namespace CardDatabase
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.btnUpload = new System.Windows.Forms.Button();
            this.btnCardList = new System.Windows.Forms.Button();
            this.pnlCardList = new System.Windows.Forms.Panel();
            this.picPreview = new System.Windows.Forms.PictureBox();
            this.lvCards = new System.Windows.Forms.ListView();
            this.cardName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.HP = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Type = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Set = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Number = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnBack = new System.Windows.Forms.Button();
            this.pnlUpload = new System.Windows.Forms.Panel();
            this.pnlInfo = new System.Windows.Forms.Panel();
            this.btnGoToList = new System.Windows.Forms.Button();
            this.btnRetry = new System.Windows.Forms.Button();
            this.btnAddCard = new System.Windows.Forms.Button();
            this.btnScan = new System.Windows.Forms.Button();
            this.txtCardNumber = new System.Windows.Forms.TextBox();
            this.txtSets = new System.Windows.Forms.TextBox();
            this.txtType = new System.Windows.Forms.TextBox();
            this.txtHP = new System.Windows.Forms.TextBox();
            this.txtCardName = new System.Windows.Forms.TextBox();
            this.lblNumber = new System.Windows.Forms.Label();
            this.lblType = new System.Windows.Forms.Label();
            this.lblHp = new System.Windows.Forms.Label();
            this.lblCardName = new System.Windows.Forms.Label();
            this.picCard = new System.Windows.Forms.PictureBox();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.lstResults = new System.Windows.Forms.ListBox();
            this.lblNotFound = new System.Windows.Forms.Label();
            this.lblSet = new System.Windows.Forms.Label();
            this.pnlCardDetail = new System.Windows.Forms.Panel();
            this.picDetailImage = new System.Windows.Forms.PictureBox();
            this.btnBackFromDetail = new System.Windows.Forms.Button();
            this.lblDetailName = new System.Windows.Forms.Label();
            this.lblDetailHP = new System.Windows.Forms.Label();
            this.lblDetailType = new System.Windows.Forms.Label();
            this.lblDetailNumber = new System.Windows.Forms.Label();
            this.lblDetailSet = new System.Windows.Forms.Label();
            this.lblAttack1 = new System.Windows.Forms.Label();
            this.lblAttack1Desc = new System.Windows.Forms.Label();
            this.lblAttack2 = new System.Windows.Forms.Label();
            this.lblAttack2Desc = new System.Windows.Forms.Label();
            this.lblWeakness = new System.Windows.Forms.Label();
            this.lblResistance = new System.Windows.Forms.Label();
            this.lblRetreat = new System.Windows.Forms.Label();
            this.lblRuleBox = new System.Windows.Forms.Label();
            this.pnlDetailText = new System.Windows.Forms.Panel();
            this.pnlCardList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPreview)).BeginInit();
            this.pnlUpload.SuspendLayout();
            this.pnlInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCard)).BeginInit();
            this.pnlCardDetail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picDetailImage)).BeginInit();
            this.pnlDetailText.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnUpload
            // 
            this.btnUpload.Location = new System.Drawing.Point(42, 56);
            this.btnUpload.Name = "btnUpload";
            this.btnUpload.Size = new System.Drawing.Size(578, 167);
            this.btnUpload.TabIndex = 0;
            this.btnUpload.Text = "Upload Card";
            this.btnUpload.UseVisualStyleBackColor = true;
            this.btnUpload.Click += new System.EventHandler(this.btnUpload_Click);
            // 
            // btnCardList
            // 
            this.btnCardList.Location = new System.Drawing.Point(42, 223);
            this.btnCardList.Name = "btnCardList";
            this.btnCardList.Size = new System.Drawing.Size(578, 167);
            this.btnCardList.TabIndex = 1;
            this.btnCardList.Text = "View Card List";
            this.btnCardList.UseVisualStyleBackColor = true;
            this.btnCardList.Click += new System.EventHandler(this.btnCardList_Click);
            // 
            // pnlCardList
            // 
            this.pnlCardList.Controls.Add(this.btnBack);
            this.pnlCardList.Controls.Add(this.picPreview);
            this.pnlCardList.Controls.Add(this.lvCards);
            this.pnlCardList.Location = new System.Drawing.Point(12, 10);
            this.pnlCardList.Name = "pnlCardList";
            this.pnlCardList.Size = new System.Drawing.Size(704, 426);
            this.pnlCardList.TabIndex = 2;
            this.pnlCardList.Visible = false;
            // 
            // picPreview
            // 
            this.picPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picPreview.Location = new System.Drawing.Point(473, 3);
            this.picPreview.Name = "picPreview";
            this.picPreview.Size = new System.Drawing.Size(228, 227);
            this.picPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPreview.TabIndex = 12;
            this.picPreview.TabStop = false;
            // 
            // lvCards
            // 
            this.lvCards.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.cardName,
            this.HP,
            this.Type,
            this.Set,
            this.Number});
            this.lvCards.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvCards.FullRowSelect = true;
            this.lvCards.GridLines = true;
            this.lvCards.HideSelection = false;
            this.lvCards.Location = new System.Drawing.Point(0, 0);
            this.lvCards.Name = "lvCards";
            this.lvCards.Size = new System.Drawing.Size(704, 426);
            this.lvCards.TabIndex = 0;
            this.lvCards.UseCompatibleStateImageBehavior = false;
            this.lvCards.View = System.Windows.Forms.View.Details;
            this.lvCards.SelectedIndexChanged += new System.EventHandler(this.lvCards_SelectedIndexChanged);
            this.lvCards.DoubleClick += new System.EventHandler(this.lvCards_DoubleClick);
            // 
            // cardName
            // 
            this.cardName.Text = "Name";
            this.cardName.Width = 120;
            // 
            // HP
            // 
            this.HP.Text = "HP";
            this.HP.Width = 50;
            // 
            // Type
            // 
            this.Type.Text = "Type";
            this.Type.Width = 100;
            // 
            // Set
            // 
            this.Set.Text = "Set";
            this.Set.Width = 120;
            // 
            // Number
            // 
            this.Number.Text = "Number";
            this.Number.Width = 80;
            // 
            // btnBack
            // 
            this.btnBack.Location = new System.Drawing.Point(3, 387);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(149, 36);
            this.btnBack.TabIndex = 11;
            this.btnBack.Text = "back";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // pnlUpload
            // 
            this.pnlUpload.Controls.Add(this.pnlInfo);
            this.pnlUpload.Controls.Add(this.picCard);
            this.pnlUpload.Location = new System.Drawing.Point(12, 10);
            this.pnlUpload.Name = "pnlUpload";
            this.pnlUpload.Size = new System.Drawing.Size(707, 426);
            this.pnlUpload.TabIndex = 3;
            this.pnlUpload.Visible = false;
            // 
            // pnlInfo
            // 
            this.pnlInfo.Controls.Add(this.lstResults);
            this.pnlInfo.Controls.Add(this.lblNotFound);
            this.pnlInfo.Controls.Add(this.lblSet);
            this.pnlInfo.Controls.Add(this.btnGoToList);
            this.pnlInfo.Controls.Add(this.btnRetry);
            this.pnlInfo.Controls.Add(this.btnAddCard);
            this.pnlInfo.Controls.Add(this.btnScan);
            this.pnlInfo.Controls.Add(this.txtCardNumber);
            this.pnlInfo.Controls.Add(this.txtSets);
            this.pnlInfo.Controls.Add(this.txtType);
            this.pnlInfo.Controls.Add(this.txtHP);
            this.pnlInfo.Controls.Add(this.txtCardName);
            this.pnlInfo.Controls.Add(this.lblNumber);
            this.pnlInfo.Controls.Add(this.lblType);
            this.pnlInfo.Controls.Add(this.lblHp);
            this.pnlInfo.Controls.Add(this.lblCardName);
            this.pnlInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlInfo.Location = new System.Drawing.Point(0, 0);
            this.pnlInfo.Name = "pnlInfo";
            this.pnlInfo.Size = new System.Drawing.Size(364, 426);
            this.pnlInfo.TabIndex = 1;
            // 
            // btnGoToList
            // 
            this.btnGoToList.Location = new System.Drawing.Point(183, 363);
            this.btnGoToList.Name = "btnGoToList";
            this.btnGoToList.Size = new System.Drawing.Size(149, 36);
            this.btnGoToList.TabIndex = 13;
            this.btnGoToList.Text = "View Cards";
            this.btnGoToList.UseVisualStyleBackColor = true;
            this.btnGoToList.Click += new System.EventHandler(this.btnGoToList_Click);
            // 
            // btnRetry
            // 
            this.btnRetry.Location = new System.Drawing.Point(24, 363);
            this.btnRetry.Name = "btnRetry";
            this.btnRetry.Size = new System.Drawing.Size(149, 36);
            this.btnRetry.TabIndex = 12;
            this.btnRetry.Text = "back";
            this.btnRetry.UseVisualStyleBackColor = true;
            this.btnRetry.Click += new System.EventHandler(this.btnRetry_Click);
            // 
            // btnAddCard
            // 
            this.btnAddCard.Location = new System.Drawing.Point(183, 321);
            this.btnAddCard.Name = "btnAddCard";
            this.btnAddCard.Size = new System.Drawing.Size(149, 36);
            this.btnAddCard.TabIndex = 11;
            this.btnAddCard.Text = "Add Card";
            this.btnAddCard.UseVisualStyleBackColor = true;
            this.btnAddCard.Click += new System.EventHandler(this.btnAddCard_Click);
            // 
            // btnScan
            // 
            this.btnScan.Location = new System.Drawing.Point(27, 321);
            this.btnScan.Name = "btnScan";
            this.btnScan.Size = new System.Drawing.Size(149, 36);
            this.btnScan.TabIndex = 10;
            this.btnScan.Text = "Upload Image";
            this.btnScan.UseVisualStyleBackColor = true;
            this.btnScan.Click += new System.EventHandler(this.btnScan_Click);
            // 
            // txtCardNumber
            // 
            this.txtCardNumber.Location = new System.Drawing.Point(183, 156);
            this.txtCardNumber.Name = "txtCardNumber";
            this.txtCardNumber.Size = new System.Drawing.Size(175, 20);
            this.txtCardNumber.TabIndex = 9;
            // 
            // txtSets
            // 
            this.txtSets.Location = new System.Drawing.Point(183, 128);
            this.txtSets.Name = "txtSets";
            this.txtSets.Size = new System.Drawing.Size(175, 20);
            this.txtSets.TabIndex = 8;
            // 
            // txtType
            // 
            this.txtType.Location = new System.Drawing.Point(183, 94);
            this.txtType.Name = "txtType";
            this.txtType.Size = new System.Drawing.Size(175, 20);
            this.txtType.TabIndex = 7;
            // 
            // txtHP
            // 
            this.txtHP.Location = new System.Drawing.Point(183, 65);
            this.txtHP.Name = "txtHP";
            this.txtHP.Size = new System.Drawing.Size(175, 20);
            this.txtHP.TabIndex = 6;
            // 
            // txtCardName
            // 
            this.txtCardName.Location = new System.Drawing.Point(183, 37);
            this.txtCardName.Name = "txtCardName";
            this.txtCardName.Size = new System.Drawing.Size(175, 20);
            this.txtCardName.TabIndex = 5;
            // 
            // lblNumber
            // 
            this.lblNumber.AutoSize = true;
            this.lblNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumber.Location = new System.Drawing.Point(19, 151);
            this.lblNumber.Name = "lblNumber";
            this.lblNumber.Size = new System.Drawing.Size(139, 25);
            this.lblNumber.TabIndex = 3;
            this.lblNumber.Text = "Card Number";
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblType.Location = new System.Drawing.Point(19, 89);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(60, 25);
            this.lblType.TabIndex = 2;
            this.lblType.Text = "Type";
            // 
            // lblHp
            // 
            this.lblHp.AutoSize = true;
            this.lblHp.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHp.Location = new System.Drawing.Point(19, 60);
            this.lblHp.Name = "lblHp";
            this.lblHp.Size = new System.Drawing.Size(41, 25);
            this.lblHp.TabIndex = 1;
            this.lblHp.Text = "HP";
            // 
            // lblCardName
            // 
            this.lblCardName.AutoSize = true;
            this.lblCardName.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCardName.Location = new System.Drawing.Point(19, 32);
            this.lblCardName.Name = "lblCardName";
            this.lblCardName.Size = new System.Drawing.Size(68, 25);
            this.lblCardName.TabIndex = 0;
            this.lblCardName.Text = "Name";
            this.lblCardName.Click += new System.EventHandler(this.lblName_Click);
            // 
            // picCard
            // 
            this.picCard.Dock = System.Windows.Forms.DockStyle.Right;
            this.picCard.Location = new System.Drawing.Point(364, 0);
            this.picCard.Name = "picCard";
            this.picCard.Size = new System.Drawing.Size(343, 426);
            this.picCard.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picCard.TabIndex = 0;
            this.picCard.TabStop = false;
            // 
            // imageList1
            // 
            this.imageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.imageList1.ImageSize = new System.Drawing.Size(50, 70);
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // lstResults
            // 
            this.lstResults.FormattingEnabled = true;
            this.lstResults.Location = new System.Drawing.Point(9, 12);
            this.lstResults.Name = "lstResults";
            this.lstResults.Size = new System.Drawing.Size(352, 225);
            this.lstResults.TabIndex = 14;
            this.lstResults.Visible = false;
            this.lstResults.SelectedIndexChanged += new System.EventHandler(this.lstResults_SelectedIndexChanged);
            // 
            // lblNotFound
            // 
            this.lblNotFound.AutoSize = true;
            this.lblNotFound.ForeColor = System.Drawing.Color.Red;
            this.lblNotFound.Location = new System.Drawing.Point(140, 287);
            this.lblNotFound.Name = "lblNotFound";
            this.lblNotFound.Size = new System.Drawing.Size(82, 13);
            this.lblNotFound.TabIndex = 15;
            this.lblNotFound.Text = "Card Not Found";
            this.lblNotFound.Visible = false;
            // 
            // lblSet
            // 
            this.lblSet.AutoSize = true;
            this.lblSet.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSet.Location = new System.Drawing.Point(19, 123);
            this.lblSet.Name = "lblSet";
            this.lblSet.Size = new System.Drawing.Size(44, 25);
            this.lblSet.TabIndex = 14;
            this.lblSet.Text = "Set";
            // 
            // pnlCardDetail
            // 
            this.pnlCardDetail.Controls.Add(this.lblRuleBox);
            this.pnlCardDetail.Controls.Add(this.lblResistance);
            this.pnlCardDetail.Controls.Add(this.lblWeakness);
            this.pnlCardDetail.Controls.Add(this.lblAttack2);
            this.pnlCardDetail.Controls.Add(this.lblAttack1);
            this.pnlCardDetail.Controls.Add(this.lblDetailSet);
            this.pnlCardDetail.Controls.Add(this.lblDetailType);
            this.pnlCardDetail.Controls.Add(this.lblDetailName);
            this.pnlCardDetail.Controls.Add(this.picDetailImage);
            this.pnlCardDetail.Controls.Add(this.pnlDetailText);
            this.pnlCardDetail.Location = new System.Drawing.Point(12, 10);
            this.pnlCardDetail.Name = "pnlCardDetail";
            this.pnlCardDetail.Size = new System.Drawing.Size(704, 426);
            this.pnlCardDetail.TabIndex = 13;
            this.pnlCardDetail.Visible = false;
            // 
            // picDetailImage
            // 
            this.picDetailImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picDetailImage.Dock = System.Windows.Forms.DockStyle.Right;
            this.picDetailImage.Location = new System.Drawing.Point(384, 0);
            this.picDetailImage.Name = "picDetailImage";
            this.picDetailImage.Size = new System.Drawing.Size(320, 426);
            this.picDetailImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picDetailImage.TabIndex = 12;
            this.picDetailImage.TabStop = false;
            // 
            // btnBackFromDetail
            // 
            this.btnBackFromDetail.Location = new System.Drawing.Point(0, 385);
            this.btnBackFromDetail.Name = "btnBackFromDetail";
            this.btnBackFromDetail.Size = new System.Drawing.Size(149, 36);
            this.btnBackFromDetail.TabIndex = 11;
            this.btnBackFromDetail.Text = "back";
            this.btnBackFromDetail.UseVisualStyleBackColor = true;
            this.btnBackFromDetail.Visible = false;
            this.btnBackFromDetail.Click += new System.EventHandler(this.btnBackFromDetail_Click);
            // 
            // lblDetailName
            // 
            this.lblDetailName.AutoSize = true;
            this.lblDetailName.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDetailName.Location = new System.Drawing.Point(15, 12);
            this.lblDetailName.Name = "lblDetailName";
            this.lblDetailName.Size = new System.Drawing.Size(68, 25);
            this.lblDetailName.TabIndex = 13;
            this.lblDetailName.Text = "Name";
            // 
            // lblDetailHP
            // 
            this.lblDetailHP.AutoSize = true;
            this.lblDetailHP.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDetailHP.Location = new System.Drawing.Point(270, 12);
            this.lblDetailHP.Name = "lblDetailHP";
            this.lblDetailHP.Size = new System.Drawing.Size(47, 25);
            this.lblDetailHP.TabIndex = 14;
            this.lblDetailHP.Text = "HP:";
            this.lblDetailHP.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.lblDetailHP.Click += new System.EventHandler(this.lblDetailHP_Click);
            // 
            // lblDetailType
            // 
            this.lblDetailType.AutoSize = true;
            this.lblDetailType.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDetailType.Location = new System.Drawing.Point(15, 37);
            this.lblDetailType.Name = "lblDetailType";
            this.lblDetailType.Size = new System.Drawing.Size(68, 25);
            this.lblDetailType.TabIndex = 15;
            this.lblDetailType.Text = "Name";
            // 
            // lblDetailNumber
            // 
            this.lblDetailNumber.AutoSize = true;
            this.lblDetailNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDetailNumber.Location = new System.Drawing.Point(227, 356);
            this.lblDetailNumber.Name = "lblDetailNumber";
            this.lblDetailNumber.Size = new System.Drawing.Size(99, 25);
            this.lblDetailNumber.TabIndex = 16;
            this.lblDetailNumber.Text = "Number: ";
            this.lblDetailNumber.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblDetailSet
            // 
            this.lblDetailSet.AutoSize = true;
            this.lblDetailSet.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDetailSet.Location = new System.Drawing.Point(15, 359);
            this.lblDetailSet.Name = "lblDetailSet";
            this.lblDetailSet.Size = new System.Drawing.Size(68, 25);
            this.lblDetailSet.TabIndex = 17;
            this.lblDetailSet.Text = "Name";
            // 
            // lblAttack1
            // 
            this.lblAttack1.AutoSize = true;
            this.lblAttack1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAttack1.Location = new System.Drawing.Point(15, 109);
            this.lblAttack1.Name = "lblAttack1";
            this.lblAttack1.Size = new System.Drawing.Size(68, 25);
            this.lblAttack1.TabIndex = 18;
            this.lblAttack1.Text = "Name";
            // 
            // lblAttack1Desc
            // 
            this.lblAttack1Desc.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAttack1Desc.Location = new System.Drawing.Point(17, 134);
            this.lblAttack1Desc.Name = "lblAttack1Desc";
            this.lblAttack1Desc.Size = new System.Drawing.Size(300, 60);
            this.lblAttack1Desc.TabIndex = 19;
            this.lblAttack1Desc.Text = "Name";
            // 
            // lblAttack2
            // 
            this.lblAttack2.AutoSize = true;
            this.lblAttack2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAttack2.Location = new System.Drawing.Point(15, 194);
            this.lblAttack2.Name = "lblAttack2";
            this.lblAttack2.Size = new System.Drawing.Size(68, 25);
            this.lblAttack2.TabIndex = 20;
            this.lblAttack2.Text = "Name";
            // 
            // lblAttack2Desc
            // 
            this.lblAttack2Desc.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAttack2Desc.Location = new System.Drawing.Point(17, 219);
            this.lblAttack2Desc.Name = "lblAttack2Desc";
            this.lblAttack2Desc.Size = new System.Drawing.Size(300, 60);
            this.lblAttack2Desc.TabIndex = 21;
            this.lblAttack2Desc.Text = "Name";
            // 
            // lblWeakness
            // 
            this.lblWeakness.AutoSize = true;
            this.lblWeakness.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWeakness.Location = new System.Drawing.Point(15, 281);
            this.lblWeakness.Name = "lblWeakness";
            this.lblWeakness.Size = new System.Drawing.Size(68, 25);
            this.lblWeakness.TabIndex = 22;
            this.lblWeakness.Text = "Name";
            // 
            // lblResistance
            // 
            this.lblResistance.AutoSize = true;
            this.lblResistance.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResistance.Location = new System.Drawing.Point(15, 306);
            this.lblResistance.Name = "lblResistance";
            this.lblResistance.Size = new System.Drawing.Size(68, 25);
            this.lblResistance.TabIndex = 23;
            this.lblResistance.Text = "Name";
            // 
            // lblRetreat
            // 
            this.lblRetreat.AutoSize = true;
            this.lblRetreat.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRetreat.Location = new System.Drawing.Point(182, 331);
            this.lblRetreat.Name = "lblRetreat";
            this.lblRetreat.Size = new System.Drawing.Size(144, 25);
            this.lblRetreat.TabIndex = 24;
            this.lblRetreat.Text = "Retreat Cost: ";
            this.lblRetreat.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblRuleBox
            // 
            this.lblRuleBox.AutoSize = true;
            this.lblRuleBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRuleBox.Location = new System.Drawing.Point(15, 331);
            this.lblRuleBox.Name = "lblRuleBox";
            this.lblRuleBox.Size = new System.Drawing.Size(68, 25);
            this.lblRuleBox.TabIndex = 25;
            this.lblRuleBox.Text = "Name";
            // 
            // pnlDetailText
            // 
            this.pnlDetailText.Controls.Add(this.btnBackFromDetail);
            this.pnlDetailText.Controls.Add(this.lblDetailNumber);
            this.pnlDetailText.Controls.Add(this.lblRetreat);
            this.pnlDetailText.Controls.Add(this.lblDetailHP);
            this.pnlDetailText.Controls.Add(this.lblAttack2Desc);
            this.pnlDetailText.Controls.Add(this.lblAttack1Desc);
            this.pnlDetailText.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlDetailText.Location = new System.Drawing.Point(0, 0);
            this.pnlDetailText.Name = "pnlDetailText";
            this.pnlDetailText.Size = new System.Drawing.Size(381, 426);
            this.pnlDetailText.TabIndex = 26;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(735, 448);
            this.Controls.Add(this.pnlCardDetail);
            this.Controls.Add(this.pnlCardList);
            this.Controls.Add(this.pnlUpload);
            this.Controls.Add(this.btnCardList);
            this.Controls.Add(this.btnUpload);
            this.Name = "Form1";
            this.Text = "Pokemon Card Database";
            this.pnlCardList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picPreview)).EndInit();
            this.pnlUpload.ResumeLayout(false);
            this.pnlInfo.ResumeLayout(false);
            this.pnlInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCard)).EndInit();
            this.pnlCardDetail.ResumeLayout(false);
            this.pnlCardDetail.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picDetailImage)).EndInit();
            this.pnlDetailText.ResumeLayout(false);
            this.pnlDetailText.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnUpload;
        private System.Windows.Forms.Button btnCardList;
        private System.Windows.Forms.Panel pnlCardList;
        private System.Windows.Forms.Panel pnlUpload;
        private System.Windows.Forms.PictureBox picCard;
        private System.Windows.Forms.Panel pnlInfo;
        private System.Windows.Forms.Label lblNumber;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.Label lblHp;
        private System.Windows.Forms.Label lblCardName;
        private System.Windows.Forms.TextBox txtCardNumber;
        private System.Windows.Forms.TextBox txtSets;
        private System.Windows.Forms.TextBox txtType;
        private System.Windows.Forms.TextBox txtHP;
        private System.Windows.Forms.TextBox txtCardName;
        private System.Windows.Forms.Button btnRetry;
        private System.Windows.Forms.Button btnAddCard;
        private System.Windows.Forms.Button btnScan;
        private System.Windows.Forms.ListView lvCards;
        private System.Windows.Forms.ColumnHeader cardName;
        private System.Windows.Forms.ColumnHeader HP;
        private System.Windows.Forms.ColumnHeader Type;
        private System.Windows.Forms.ColumnHeader Set;
        private System.Windows.Forms.ColumnHeader Number;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.Button btnGoToList;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.PictureBox picPreview;
        private System.Windows.Forms.ListBox lstResults;
        private System.Windows.Forms.Label lblNotFound;
        private System.Windows.Forms.Label lblSet;
        private System.Windows.Forms.Panel pnlCardDetail;
        private System.Windows.Forms.Label lblRuleBox;
        private System.Windows.Forms.Label lblRetreat;
        private System.Windows.Forms.Label lblResistance;
        private System.Windows.Forms.Label lblWeakness;
        private System.Windows.Forms.Label lblAttack2Desc;
        private System.Windows.Forms.Label lblAttack2;
        private System.Windows.Forms.Label lblAttack1Desc;
        private System.Windows.Forms.Label lblAttack1;
        private System.Windows.Forms.Label lblDetailSet;
        private System.Windows.Forms.Label lblDetailNumber;
        private System.Windows.Forms.Label lblDetailType;
        private System.Windows.Forms.Label lblDetailHP;
        private System.Windows.Forms.Label lblDetailName;
        private System.Windows.Forms.PictureBox picDetailImage;
        private System.Windows.Forms.Button btnBackFromDetail;
        private System.Windows.Forms.Panel pnlDetailText;
    }
}

