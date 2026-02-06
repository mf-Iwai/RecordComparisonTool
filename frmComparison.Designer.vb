<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmComparison
    Inherits System.Windows.Forms.Form

    'フォームがコンポーネントの一覧をクリーンアップするために dispose をオーバーライドします。
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Windows フォーム デザイナーで必要です。
    Private components As System.ComponentModel.IContainer

    'メモ: 以下のプロシージャは Windows フォーム デザイナーで必要です。
    'Windows フォーム デザイナーを使用して変更できます。  
    'コード エディターを使って変更しないでください。
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        Dim DataGridViewCellStyle4 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As DataGridViewCellStyle = New DataGridViewCellStyle()
        cmdClose = New Button()
        pnlRecord = New Panel()
        dgvRecord2 = New DataGridView()
        splRecord = New Splitter()
        dgvRecord1 = New DataGridView()
        cmdSelTo1 = New Button()
        cmdSelTo2 = New Button()
        fraMaster = New GroupBox()
        lblNoPrimaryKeyDetail = New Label()
        lblDifferenceDetail = New Label()
        lblDefaultDetail = New Label()
        lblNoPrimaryKey = New Label()
        lblDifference = New Label()
        lblDefault = New Label()
        chkTableDiffer = New CheckBox()
        dgvTable = New DataGridView()
        clmTableName = New DataGridViewTextBoxColumn()
        clmPrimaryKey = New DataGridViewComboBoxColumn()
        txtSchemaName = New TextBox()
        lblMasterName = New Label()
        chkRecordDiffer = New CheckBox()
        lblDifferMessage = New Label()
        bgwBackground = New ComponentModel.BackgroundWorker()
        cmdDiffResult = New Button()
        cmdCertificate = New Button()
        prbBackground = New ProgressBar()
        cmdBackCancel = New Button()
        cmsRightClickMenu = New ContextMenuStrip(components)
        内容詳細表示ToolStripMenuItem = New ToolStripMenuItem()
        データコピーToolStripMenuItem = New ToolStripMenuItem()
        lblBreakMessage = New Label()
        chkGridSynchronization = New CheckBox()
        fraKeySettings = New GroupBox()
        cmdUnSelectAll = New Button()
        cmdSelectAll = New Button()
        cmdDone = New Button()
        dgvKeySettings = New DataGridView()
        clmSelectBox = New DataGridViewCheckBoxColumn()
        clmPrimary = New DataGridViewTextBoxColumn()
        clmFieldName = New DataGridViewTextBoxColumn()
        clmDataType = New DataGridViewTextBoxColumn()
        clmDescription = New DataGridViewTextBoxColumn()
        pnlRecord.SuspendLayout()
        CType(dgvRecord2, ComponentModel.ISupportInitialize).BeginInit()
        CType(dgvRecord1, ComponentModel.ISupportInitialize).BeginInit()
        fraMaster.SuspendLayout()
        CType(dgvTable, ComponentModel.ISupportInitialize).BeginInit()
        cmsRightClickMenu.SuspendLayout()
        fraKeySettings.SuspendLayout()
        CType(dgvKeySettings, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' cmdClose
        ' 
        cmdClose.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        cmdClose.Location = New Point(1094, 714)
        cmdClose.Name = "cmdClose"
        cmdClose.Size = New Size(139, 36)
        cmdClose.TabIndex = 6
        cmdClose.Text = "閉じる"
        cmdClose.UseVisualStyleBackColor = True
        ' 
        ' pnlRecord
        ' 
        pnlRecord.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        pnlRecord.Controls.Add(dgvRecord2)
        pnlRecord.Controls.Add(splRecord)
        pnlRecord.Controls.Add(dgvRecord1)
        pnlRecord.Location = New Point(379, 33)
        pnlRecord.Name = "pnlRecord"
        pnlRecord.Size = New Size(854, 675)
        pnlRecord.TabIndex = 5
        ' 
        ' dgvRecord2
        ' 
        dgvRecord2.AllowUserToAddRows = False
        dgvRecord2.AllowUserToDeleteRows = False
        dgvRecord2.AllowUserToResizeRows = False
        dgvRecord2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvRecord2.Dock = DockStyle.Fill
        dgvRecord2.Location = New Point(0, 321)
        dgvRecord2.MultiSelect = False
        dgvRecord2.Name = "dgvRecord2"
        dgvRecord2.ReadOnly = True
        dgvRecord2.RowTemplate.Height = 21
        dgvRecord2.Size = New Size(854, 354)
        dgvRecord2.TabIndex = 10
        ' 
        ' splRecord
        ' 
        splRecord.Dock = DockStyle.Top
        splRecord.Location = New Point(0, 318)
        splRecord.MinExtra = 100
        splRecord.MinSize = 100
        splRecord.Name = "splRecord"
        splRecord.Size = New Size(854, 3)
        splRecord.TabIndex = 9
        splRecord.TabStop = False
        ' 
        ' dgvRecord1
        ' 
        dgvRecord1.AllowUserToAddRows = False
        dgvRecord1.AllowUserToDeleteRows = False
        dgvRecord1.AllowUserToResizeRows = False
        dgvRecord1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvRecord1.Dock = DockStyle.Top
        dgvRecord1.Location = New Point(0, 0)
        dgvRecord1.MultiSelect = False
        dgvRecord1.Name = "dgvRecord1"
        dgvRecord1.ReadOnly = True
        dgvRecord1.RowTemplate.Height = 21
        dgvRecord1.Size = New Size(854, 318)
        dgvRecord1.TabIndex = 8
        ' 
        ' cmdSelTo1
        ' 
        cmdSelTo1.Location = New Point(337, 251)
        cmdSelTo1.Name = "cmdSelTo1"
        cmdSelTo1.Size = New Size(36, 98)
        cmdSelTo1.TabIndex = 1
        cmdSelTo1.Text = "△"
        cmdSelTo1.UseVisualStyleBackColor = True
        ' 
        ' cmdSelTo2
        ' 
        cmdSelTo2.Location = New Point(337, 355)
        cmdSelTo2.Name = "cmdSelTo2"
        cmdSelTo2.Size = New Size(36, 98)
        cmdSelTo2.TabIndex = 2
        cmdSelTo2.Text = "▽"
        cmdSelTo2.UseVisualStyleBackColor = True
        ' 
        ' fraMaster
        ' 
        fraMaster.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left
        fraMaster.Controls.Add(lblNoPrimaryKeyDetail)
        fraMaster.Controls.Add(lblDifferenceDetail)
        fraMaster.Controls.Add(lblDefaultDetail)
        fraMaster.Controls.Add(lblNoPrimaryKey)
        fraMaster.Controls.Add(lblDifference)
        fraMaster.Controls.Add(lblDefault)
        fraMaster.Controls.Add(chkTableDiffer)
        fraMaster.Controls.Add(dgvTable)
        fraMaster.Controls.Add(txtSchemaName)
        fraMaster.Controls.Add(lblMasterName)
        fraMaster.Location = New Point(12, 12)
        fraMaster.Name = "fraMaster"
        fraMaster.Size = New Size(319, 696)
        fraMaster.TabIndex = 0
        fraMaster.TabStop = False
        fraMaster.Text = "DBスキーマ"
        ' 
        ' lblNoPrimaryKeyDetail
        ' 
        lblNoPrimaryKeyDetail.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        lblNoPrimaryKeyDetail.Location = New Point(155, 669)
        lblNoPrimaryKeyDetail.Name = "lblNoPrimaryKeyDetail"
        lblNoPrimaryKeyDetail.Size = New Size(157, 20)
        lblNoPrimaryKeyDetail.TabIndex = 9
        lblNoPrimaryKeyDetail.Text = "主キー無しテーブル"
        lblNoPrimaryKeyDetail.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblDifferenceDetail
        ' 
        lblDifferenceDetail.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        lblDifferenceDetail.Location = New Point(155, 644)
        lblDifferenceDetail.Name = "lblDifferenceDetail"
        lblDifferenceDetail.Size = New Size(157, 20)
        lblDifferenceDetail.TabIndex = 8
        lblDifferenceDetail.Text = "相違のあるテーブル"
        lblDifferenceDetail.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblDefaultDetail
        ' 
        lblDefaultDetail.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        lblDefaultDetail.Location = New Point(155, 619)
        lblDefaultDetail.Name = "lblDefaultDetail"
        lblDefaultDetail.Size = New Size(157, 20)
        lblDefaultDetail.TabIndex = 7
        lblDefaultDetail.Text = "相違のないテーブル"
        lblDefaultDetail.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblNoPrimaryKey
        ' 
        lblNoPrimaryKey.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        lblNoPrimaryKey.BorderStyle = BorderStyle.FixedSingle
        lblNoPrimaryKey.Location = New Point(10, 669)
        lblNoPrimaryKey.Name = "lblNoPrimaryKey"
        lblNoPrimaryKey.Size = New Size(139, 20)
        lblNoPrimaryKey.TabIndex = 6
        lblNoPrimaryKey.Text = "テーブル名"
        lblNoPrimaryKey.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblDifference
        ' 
        lblDifference.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        lblDifference.BorderStyle = BorderStyle.FixedSingle
        lblDifference.Location = New Point(10, 644)
        lblDifference.Name = "lblDifference"
        lblDifference.Size = New Size(139, 20)
        lblDifference.TabIndex = 5
        lblDifference.Text = "テーブル名"
        lblDifference.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblDefault
        ' 
        lblDefault.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        lblDefault.BorderStyle = BorderStyle.FixedSingle
        lblDefault.Location = New Point(10, 619)
        lblDefault.Name = "lblDefault"
        lblDefault.Size = New Size(139, 20)
        lblDefault.TabIndex = 4
        lblDefault.Text = "テーブル名"
        lblDefault.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' chkTableDiffer
        ' 
        chkTableDiffer.AutoSize = True
        chkTableDiffer.Location = New Point(192, 50)
        chkTableDiffer.Name = "chkTableDiffer"
        chkTableDiffer.Size = New Size(122, 20)
        chkTableDiffer.TabIndex = 2
        chkTableDiffer.Text = "相違のみ表示"
        chkTableDiffer.UseVisualStyleBackColor = True
        ' 
        ' dgvTable
        ' 
        dgvTable.AllowUserToAddRows = False
        dgvTable.AllowUserToDeleteRows = False
        dgvTable.AllowUserToResizeRows = False
        dgvTable.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left
        DataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle4.BackColor = SystemColors.Control
        DataGridViewCellStyle4.Font = New Font("ＭＳ ゴシック", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(128))
        DataGridViewCellStyle4.ForeColor = SystemColors.WindowText
        DataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight
        DataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText
        DataGridViewCellStyle4.WrapMode = DataGridViewTriState.True
        dgvTable.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle4
        dgvTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvTable.Columns.AddRange(New DataGridViewColumn() {clmTableName, clmPrimaryKey})
        dgvTable.Location = New Point(6, 76)
        dgvTable.MultiSelect = False
        dgvTable.Name = "dgvTable"
        dgvTable.RowHeadersVisible = False
        dgvTable.RowTemplate.Height = 21
        dgvTable.ScrollBars = ScrollBars.Vertical
        dgvTable.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvTable.Size = New Size(306, 540)
        dgvTable.TabIndex = 3
        ' 
        ' clmTableName
        ' 
        clmTableName.HeaderText = "テーブル名"
        clmTableName.Name = "clmTableName"
        clmTableName.ReadOnly = True
        clmTableName.Width = 215
        ' 
        ' clmPrimaryKey
        ' 
        DataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter
        clmPrimaryKey.DefaultCellStyle = DataGridViewCellStyle5
        clmPrimaryKey.FlatStyle = FlatStyle.Popup
        clmPrimaryKey.HeaderText = "キー"
        clmPrimaryKey.Name = "clmPrimaryKey"
        clmPrimaryKey.Resizable = DataGridViewTriState.False
        clmPrimaryKey.SortMode = DataGridViewColumnSortMode.Automatic
        clmPrimaryKey.Width = 90
        ' 
        ' txtSchemaName
        ' 
        txtSchemaName.Location = New Point(99, 21)
        txtSchemaName.Name = "txtSchemaName"
        txtSchemaName.ReadOnly = True
        txtSchemaName.Size = New Size(213, 23)
        txtSchemaName.TabIndex = 1
        ' 
        ' lblMasterName
        ' 
        lblMasterName.AutoSize = True
        lblMasterName.Location = New Point(6, 24)
        lblMasterName.Name = "lblMasterName"
        lblMasterName.Size = New Size(87, 16)
        lblMasterName.TabIndex = 0
        lblMasterName.Text = "スキーマ名"
        ' 
        ' chkRecordDiffer
        ' 
        chkRecordDiffer.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        chkRecordDiffer.AutoSize = True
        chkRecordDiffer.Font = New Font("ＭＳ ゴシック", 9.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(128))
        chkRecordDiffer.Location = New Point(1047, 17)
        chkRecordDiffer.Name = "chkRecordDiffer"
        chkRecordDiffer.Size = New Size(96, 16)
        chkRecordDiffer.TabIndex = 4
        chkRecordDiffer.Text = "相違のみ表示"
        chkRecordDiffer.UseVisualStyleBackColor = True
        ' 
        ' lblDifferMessage
        ' 
        lblDifferMessage.AutoSize = True
        lblDifferMessage.Font = New Font("ＭＳ ゴシック", 12.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(128))
        lblDifferMessage.ForeColor = Color.Red
        lblDifferMessage.Location = New Point(376, 14)
        lblDifferMessage.Name = "lblDifferMessage"
        lblDifferMessage.Size = New Size(314, 16)
        lblDifferMessage.TabIndex = 3
        lblDifferMessage.Text = "★★★ 差分レコードがあります ★★★"
        lblDifferMessage.Visible = False
        ' 
        ' bgwBackground
        ' 
        ' 
        ' cmdDiffResult
        ' 
        cmdDiffResult.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        cmdDiffResult.Location = New Point(12, 714)
        cmdDiffResult.Name = "cmdDiffResult"
        cmdDiffResult.Size = New Size(149, 36)
        cmdDiffResult.TabIndex = 7
        cmdDiffResult.Text = "結果出力"
        cmdDiffResult.UseVisualStyleBackColor = True
        ' 
        ' cmdCertificate
        ' 
        cmdCertificate.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        cmdCertificate.Location = New Point(182, 714)
        cmdCertificate.Name = "cmdCertificate"
        cmdCertificate.Size = New Size(149, 36)
        cmdCertificate.TabIndex = 8
        cmdCertificate.Text = "証明出力"
        cmdCertificate.UseVisualStyleBackColor = True
        ' 
        ' prbBackground
        ' 
        prbBackground.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        prbBackground.Location = New Point(379, 714)
        prbBackground.Name = "prbBackground"
        prbBackground.Size = New Size(328, 36)
        prbBackground.TabIndex = 9
        ' 
        ' cmdBackCancel
        ' 
        cmdBackCancel.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        cmdBackCancel.Location = New Point(713, 714)
        cmdBackCancel.Name = "cmdBackCancel"
        cmdBackCancel.Size = New Size(139, 36)
        cmdBackCancel.TabIndex = 10
        cmdBackCancel.Text = "処理中断"
        cmdBackCancel.UseVisualStyleBackColor = True
        ' 
        ' cmsRightClickMenu
        ' 
        cmsRightClickMenu.Items.AddRange(New ToolStripItem() {内容詳細表示ToolStripMenuItem, データコピーToolStripMenuItem})
        cmsRightClickMenu.Name = "cmsRightClickMenu"
        cmsRightClickMenu.Size = New Size(147, 48)
        ' 
        ' 内容詳細表示ToolStripMenuItem
        ' 
        内容詳細表示ToolStripMenuItem.Name = "内容詳細表示ToolStripMenuItem"
        内容詳細表示ToolStripMenuItem.Size = New Size(146, 22)
        内容詳細表示ToolStripMenuItem.Text = "内容詳細表示"
        ' 
        ' データコピーToolStripMenuItem
        ' 
        データコピーToolStripMenuItem.Name = "データコピーToolStripMenuItem"
        データコピーToolStripMenuItem.Size = New Size(146, 22)
        データコピーToolStripMenuItem.Text = "データコピー"
        ' 
        ' lblBreakMessage
        ' 
        lblBreakMessage.AutoSize = True
        lblBreakMessage.Font = New Font("ＭＳ ゴシック", 12.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(128))
        lblBreakMessage.ForeColor = Color.Red
        lblBreakMessage.Location = New Point(376, 14)
        lblBreakMessage.Name = "lblBreakMessage"
        lblBreakMessage.Size = New Size(664, 16)
        lblBreakMessage.TabIndex = 11
        lblBreakMessage.Text = "★★★ 比較作業を続ける場合「閉じる」を押下して再度テーブルを選択して下さい ★★★"
        lblBreakMessage.Visible = False
        ' 
        ' chkGridSynchronization
        ' 
        chkGridSynchronization.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        chkGridSynchronization.AutoSize = True
        chkGridSynchronization.Checked = True
        chkGridSynchronization.CheckState = CheckState.Checked
        chkGridSynchronization.Font = New Font("ＭＳ ゴシック", 9.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(128))
        chkGridSynchronization.Location = New Point(1149, 17)
        chkGridSynchronization.Name = "chkGridSynchronization"
        chkGridSynchronization.Size = New Size(96, 16)
        chkGridSynchronization.TabIndex = 12
        chkGridSynchronization.Text = "グリッド同期"
        chkGridSynchronization.UseVisualStyleBackColor = True
        ' 
        ' fraKeySettings
        ' 
        fraKeySettings.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        fraKeySettings.Controls.Add(cmdUnSelectAll)
        fraKeySettings.Controls.Add(cmdSelectAll)
        fraKeySettings.Controls.Add(cmdDone)
        fraKeySettings.Controls.Add(dgvKeySettings)
        fraKeySettings.Location = New Point(337, 12)
        fraKeySettings.Name = "fraKeySettings"
        fraKeySettings.Size = New Size(925, 745)
        fraKeySettings.TabIndex = 14
        fraKeySettings.TabStop = False
        fraKeySettings.Text = "キー選択画面"
        ' 
        ' cmdUnSelectAll
        ' 
        cmdUnSelectAll.Location = New Point(854, -1)
        cmdUnSelectAll.Name = "cmdUnSelectAll"
        cmdUnSelectAll.Size = New Size(65, 23)
        cmdUnSelectAll.TabIndex = 10
        cmdUnSelectAll.Text = "全選択"
        cmdUnSelectAll.UseVisualStyleBackColor = True
        ' 
        ' cmdSelectAll
        ' 
        cmdSelectAll.Location = New Point(783, -1)
        cmdSelectAll.Name = "cmdSelectAll"
        cmdSelectAll.Size = New Size(65, 23)
        cmdSelectAll.TabIndex = 9
        cmdSelectAll.Text = "全選択"
        cmdSelectAll.UseVisualStyleBackColor = True
        ' 
        ' cmdDone
        ' 
        cmdDone.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        cmdDone.Location = New Point(759, 702)
        cmdDone.Name = "cmdDone"
        cmdDone.Size = New Size(149, 36)
        cmdDone.TabIndex = 8
        cmdDone.Text = "選択終了"
        cmdDone.UseVisualStyleBackColor = True
        ' 
        ' dgvKeySettings
        ' 
        dgvKeySettings.AllowUserToAddRows = False
        dgvKeySettings.AllowUserToDeleteRows = False
        dgvKeySettings.AllowUserToResizeRows = False
        dgvKeySettings.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        dgvKeySettings.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvKeySettings.Columns.AddRange(New DataGridViewColumn() {clmSelectBox, clmPrimary, clmFieldName, clmDataType, clmDescription})
        dgvKeySettings.Location = New Point(6, 24)
        dgvKeySettings.Name = "dgvKeySettings"
        dgvKeySettings.RowHeadersVisible = False
        dgvKeySettings.RowTemplate.Height = 21
        dgvKeySettings.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvKeySettings.Size = New Size(913, 674)
        dgvKeySettings.TabIndex = 0
        ' 
        ' clmSelectBox
        ' 
        clmSelectBox.HeaderText = "選択"
        clmSelectBox.Name = "clmSelectBox"
        clmSelectBox.Resizable = DataGridViewTriState.True
        clmSelectBox.SortMode = DataGridViewColumnSortMode.Automatic
        clmSelectBox.Width = 30
        ' 
        ' clmPrimary
        ' 
        clmPrimary.HeaderText = "主"
        clmPrimary.Name = "clmPrimary"
        clmPrimary.ReadOnly = True
        clmPrimary.Width = 30
        ' 
        ' clmFieldName
        ' 
        clmFieldName.HeaderText = "フィールド名"
        clmFieldName.Name = "clmFieldName"
        clmFieldName.ReadOnly = True
        clmFieldName.Width = 150
        ' 
        ' clmDataType
        ' 
        DataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleCenter
        clmDataType.DefaultCellStyle = DataGridViewCellStyle6
        clmDataType.HeaderText = "データ型"
        clmDataType.Name = "clmDataType"
        clmDataType.ReadOnly = True
        ' 
        ' clmDescription
        ' 
        clmDescription.HeaderText = "備考"
        clmDescription.Name = "clmDescription"
        clmDescription.ReadOnly = True
        clmDescription.Width = 600
        ' 
        ' frmComparison
        ' 
        AutoScaleDimensions = New SizeF(8.0F, 16.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1264, 761)
        Controls.Add(fraKeySettings)
        Controls.Add(chkGridSynchronization)
        Controls.Add(cmdBackCancel)
        Controls.Add(prbBackground)
        Controls.Add(cmdCertificate)
        Controls.Add(cmdDiffResult)
        Controls.Add(lblDifferMessage)
        Controls.Add(chkRecordDiffer)
        Controls.Add(fraMaster)
        Controls.Add(cmdSelTo2)
        Controls.Add(cmdSelTo1)
        Controls.Add(cmdClose)
        Controls.Add(pnlRecord)
        Controls.Add(lblBreakMessage)
        Font = New Font("ＭＳ ゴシック", 12.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(128))
        Margin = New Padding(4)
        MinimumSize = New Size(1280, 784)
        Name = "frmComparison"
        ShowInTaskbar = False
        StartPosition = FormStartPosition.CenterParent
        Text = "レコード比較ツール"
        pnlRecord.ResumeLayout(False)
        CType(dgvRecord2, ComponentModel.ISupportInitialize).EndInit()
        CType(dgvRecord1, ComponentModel.ISupportInitialize).EndInit()
        fraMaster.ResumeLayout(False)
        fraMaster.PerformLayout()
        CType(dgvTable, ComponentModel.ISupportInitialize).EndInit()
        cmsRightClickMenu.ResumeLayout(False)
        fraKeySettings.ResumeLayout(False)
        CType(dgvKeySettings, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()

    End Sub
    Friend WithEvents cmdClose As System.Windows.Forms.Button
    Friend WithEvents pnlRecord As System.Windows.Forms.Panel
    Friend WithEvents dgvRecord2 As System.Windows.Forms.DataGridView
    Friend WithEvents splRecord As System.Windows.Forms.Splitter
    Friend WithEvents dgvRecord1 As System.Windows.Forms.DataGridView
    Friend WithEvents cmdSelTo1 As System.Windows.Forms.Button
    Friend WithEvents cmdSelTo2 As System.Windows.Forms.Button
    Friend WithEvents fraMaster As System.Windows.Forms.GroupBox
    Friend WithEvents chkTableDiffer As System.Windows.Forms.CheckBox
    Friend WithEvents dgvTable As System.Windows.Forms.DataGridView
    Friend WithEvents txtSchemaName As System.Windows.Forms.TextBox
    Friend WithEvents lblMasterName As System.Windows.Forms.Label
    Friend WithEvents chkRecordDiffer As System.Windows.Forms.CheckBox
    Friend WithEvents lblDifferMessage As System.Windows.Forms.Label
    Friend WithEvents bgwBackground As System.ComponentModel.BackgroundWorker
    Friend WithEvents cmdDiffResult As System.Windows.Forms.Button
    Friend WithEvents cmdCertificate As System.Windows.Forms.Button
    Friend WithEvents prbBackground As System.Windows.Forms.ProgressBar
    Friend WithEvents cmdBackCancel As System.Windows.Forms.Button
    Friend WithEvents cmsRightClickMenu As System.Windows.Forms.ContextMenuStrip
    Friend WithEvents 内容詳細表示ToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents データコピーToolStripMenuItem As System.Windows.Forms.ToolStripMenuItem
    Friend WithEvents lblBreakMessage As System.Windows.Forms.Label
    Friend WithEvents chkGridSynchronization As System.Windows.Forms.CheckBox
    Friend WithEvents lblNoPrimaryKey As System.Windows.Forms.Label
    Friend WithEvents lblDifference As System.Windows.Forms.Label
    Friend WithEvents lblDefault As System.Windows.Forms.Label
    Friend WithEvents lblNoPrimaryKeyDetail As System.Windows.Forms.Label
    Friend WithEvents lblDifferenceDetail As System.Windows.Forms.Label
    Friend WithEvents lblDefaultDetail As System.Windows.Forms.Label
    Friend WithEvents fraKeySettings As System.Windows.Forms.GroupBox
    Friend WithEvents dgvKeySettings As System.Windows.Forms.DataGridView
    Friend WithEvents cmdDone As System.Windows.Forms.Button
    Friend WithEvents cmdUnSelectAll As System.Windows.Forms.Button
    Friend WithEvents cmdSelectAll As System.Windows.Forms.Button
    Friend WithEvents clmSelectBox As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents clmPrimary As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmFieldName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmDataType As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmDescription As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmTableName As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents clmPrimaryKey As System.Windows.Forms.DataGridViewComboBoxColumn
End Class
