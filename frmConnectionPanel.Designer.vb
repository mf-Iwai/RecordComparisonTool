<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmConnectionPanel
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        optMode = New RadioButton()
        cmdFileWacher = New Button()
        OpenFileDialog_mdb = New OpenFileDialog()
        OpenFileDialog_Excel = New OpenFileDialog()
        pnlIRIS = New Panel()
        cmdSelectConnectionIRIS = New Button()
        cmbTableList_IRIS = New ComboBox()
        cmdDisConnectIRIS = New Button()
        lblIRISPort = New Label()
        cmbSchemaList_IRIS = New ComboBox()
        lblIRISServer = New Label()
        Label9 = New Label()
        lblIRISNameSpace = New Label()
        Label11 = New Label()
        lblIRISUser = New Label()
        pnlIRIS.SuspendLayout()
        SuspendLayout()
        ' 
        ' optMode
        ' 
        optMode.Appearance = Appearance.Button
        optMode.AutoCheck = False
        optMode.BackColor = Color.Gold
        optMode.Font = New Font("MS UI Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(128))
        optMode.Location = New Point(270, 375)
        optMode.Margin = New Padding(4)
        optMode.Name = "optMode"
        optMode.Size = New Size(204, 52)
        optMode.TabIndex = 10
        optMode.Text = "INPUT"
        optMode.TextAlign = ContentAlignment.MiddleCenter
        optMode.UseVisualStyleBackColor = False
        ' 
        ' cmdFileWacher
        ' 
        cmdFileWacher.BackColor = Color.Orange
        cmdFileWacher.Font = New Font("MS UI Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(128))
        cmdFileWacher.Location = New Point(270, 435)
        cmdFileWacher.Margin = New Padding(4)
        cmdFileWacher.Name = "cmdFileWacher"
        cmdFileWacher.Size = New Size(204, 52)
        cmdFileWacher.TabIndex = 13
        cmdFileWacher.Text = "Start Auto Update"
        cmdFileWacher.UseVisualStyleBackColor = False
        ' 
        ' OpenFileDialog_mdb
        ' 
        OpenFileDialog_mdb.FileName = "OpenFileDialog_mdb"
        ' 
        ' OpenFileDialog_Excel
        ' 
        OpenFileDialog_Excel.FileName = "OpenFileDialog_mdb"
        ' 
        ' pnlIRIS
        ' 
        pnlIRIS.BackColor = Color.Transparent
        pnlIRIS.Controls.Add(cmdSelectConnectionIRIS)
        pnlIRIS.Controls.Add(cmbTableList_IRIS)
        pnlIRIS.Controls.Add(cmdDisConnectIRIS)
        pnlIRIS.Controls.Add(lblIRISPort)
        pnlIRIS.Controls.Add(cmbSchemaList_IRIS)
        pnlIRIS.Controls.Add(lblIRISServer)
        pnlIRIS.Controls.Add(Label9)
        pnlIRIS.Controls.Add(lblIRISNameSpace)
        pnlIRIS.Controls.Add(Label11)
        pnlIRIS.Controls.Add(lblIRISUser)
        pnlIRIS.Location = New Point(7, 12)
        pnlIRIS.Margin = New Padding(4)
        pnlIRIS.Name = "pnlIRIS"
        pnlIRIS.Size = New Size(476, 165)
        pnlIRIS.TabIndex = 15
        ' 
        ' cmdSelectConnectionIRIS
        ' 
        cmdSelectConnectionIRIS.BackColor = Color.Transparent
        cmdSelectConnectionIRIS.Font = New Font("MS UI Gothic", 9F)
        cmdSelectConnectionIRIS.Location = New Point(266, 8)
        cmdSelectConnectionIRIS.Margin = New Padding(4)
        cmdSelectConnectionIRIS.Name = "cmdSelectConnectionIRIS"
        cmdSelectConnectionIRIS.Size = New Size(204, 45)
        cmdSelectConnectionIRIS.TabIndex = 3
        cmdSelectConnectionIRIS.Text = "Select"
        cmdSelectConnectionIRIS.UseVisualStyleBackColor = False
        ' 
        ' cmbTableList_IRIS
        ' 
        cmbTableList_IRIS.DropDownStyle = ComboBoxStyle.DropDownList
        cmbTableList_IRIS.Font = New Font("MS UI Gothic", 9F)
        cmbTableList_IRIS.FormattingEnabled = True
        cmbTableList_IRIS.Location = New Point(108, 135)
        cmbTableList_IRIS.Margin = New Padding(4)
        cmbTableList_IRIS.Name = "cmbTableList_IRIS"
        cmbTableList_IRIS.Size = New Size(360, 20)
        cmbTableList_IRIS.TabIndex = 12
        ' 
        ' cmdDisConnectIRIS
        ' 
        cmdDisConnectIRIS.BackColor = Color.Transparent
        cmdDisConnectIRIS.Font = New Font("MS UI Gothic", 9F)
        cmdDisConnectIRIS.Location = New Point(266, 60)
        cmdDisConnectIRIS.Margin = New Padding(4)
        cmdDisConnectIRIS.Name = "cmdDisConnectIRIS"
        cmdDisConnectIRIS.Size = New Size(204, 45)
        cmdDisConnectIRIS.TabIndex = 3
        cmdDisConnectIRIS.Text = "Disconnect"
        cmdDisConnectIRIS.UseVisualStyleBackColor = False
        ' 
        ' lblIRISPort
        ' 
        lblIRISPort.AutoSize = True
        lblIRISPort.Font = New Font("MS UI Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(128))
        lblIRISPort.Location = New Point(8, 36)
        lblIRISPort.Margin = New Padding(4, 0, 4, 0)
        lblIRISPort.Name = "lblIRISPort"
        lblIRISPort.Size = New Size(79, 13)
        lblIRISPort.TabIndex = 5
        lblIRISPort.Text = "Port           :"
        ' 
        ' cmbSchemaList_IRIS
        ' 
        cmbSchemaList_IRIS.DropDownStyle = ComboBoxStyle.DropDownList
        cmbSchemaList_IRIS.Font = New Font("MS UI Gothic", 9F)
        cmbSchemaList_IRIS.FormattingEnabled = True
        cmbSchemaList_IRIS.Location = New Point(108, 106)
        cmbSchemaList_IRIS.Margin = New Padding(4)
        cmbSchemaList_IRIS.Name = "cmbSchemaList_IRIS"
        cmbSchemaList_IRIS.Size = New Size(360, 20)
        cmbSchemaList_IRIS.TabIndex = 12
        ' 
        ' lblIRISServer
        ' 
        lblIRISServer.AutoSize = True
        lblIRISServer.Font = New Font("MS UI Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(128))
        lblIRISServer.Location = New Point(9, 14)
        lblIRISServer.Margin = New Padding(4, 0, 4, 0)
        lblIRISServer.Name = "lblIRISServer"
        lblIRISServer.Size = New Size(80, 13)
        lblIRISServer.TabIndex = 6
        lblIRISServer.Text = "Server        :"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("MS UI Gothic", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(128))
        Label9.Location = New Point(8, 139)
        Label9.Margin = New Padding(4, 0, 4, 0)
        Label9.Name = "Label9"
        Label9.Size = New Size(77, 13)
        Label9.TabIndex = 9
        Label9.Text = "TableName"
        ' 
        ' lblIRISNameSpace
        ' 
        lblIRISNameSpace.AutoSize = True
        lblIRISNameSpace.Font = New Font("MS UI Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(128))
        lblIRISNameSpace.Location = New Point(8, 59)
        lblIRISNameSpace.Margin = New Padding(4, 0, 4, 0)
        lblIRISNameSpace.Name = "lblIRISNameSpace"
        lblIRISNameSpace.Size = New Size(79, 13)
        lblIRISNameSpace.TabIndex = 7
        lblIRISNameSpace.Text = "NameSpace :"
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Font = New Font("MS UI Gothic", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(128))
        Label11.Location = New Point(8, 111)
        Label11.Margin = New Padding(4, 0, 4, 0)
        Label11.Name = "Label11"
        Label11.Size = New Size(58, 13)
        Label11.TabIndex = 7
        Label11.Text = "Schema"
        ' 
        ' lblIRISUser
        ' 
        lblIRISUser.AutoSize = True
        lblIRISUser.Font = New Font("MS UI Gothic", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(128))
        lblIRISUser.Location = New Point(8, 85)
        lblIRISUser.Margin = New Padding(4, 0, 4, 0)
        lblIRISUser.Name = "lblIRISUser"
        lblIRISUser.Size = New Size(80, 13)
        lblIRISUser.TabIndex = 7
        lblIRISUser.Text = "USER ID      :"
        ' 
        ' frmConnectionPanel
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.Highlight
        ClientSize = New Size(490, 542)
        Controls.Add(pnlIRIS)
        Controls.Add(optMode)
        Controls.Add(cmdFileWacher)
        Margin = New Padding(4)
        Name = "frmConnectionPanel"
        Text = "frmConnectionPanel"
        pnlIRIS.ResumeLayout(False)
        pnlIRIS.PerformLayout()
        ResumeLayout(False)

    End Sub
    Friend WithEvents optMode As System.Windows.Forms.RadioButton
    Friend WithEvents cmdFileWacher As System.Windows.Forms.Button
    Friend WithEvents OpenFileDialog_mdb As System.Windows.Forms.OpenFileDialog
    Friend WithEvents OpenFileDialog_Excel As System.Windows.Forms.OpenFileDialog
    Public WithEvents pnlIRIS As System.Windows.Forms.Panel
    Friend WithEvents cmdSelectConnectionIRIS As System.Windows.Forms.Button
    Friend WithEvents cmbTableList_IRIS As System.Windows.Forms.ComboBox
    Friend WithEvents cmdDisConnectIRIS As System.Windows.Forms.Button
    Friend WithEvents lblIRISPort As System.Windows.Forms.Label
    Friend WithEvents cmbSchemaList_IRIS As System.Windows.Forms.ComboBox
    Friend WithEvents lblIRISServer As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents lblIRISNameSpace As System.Windows.Forms.Label
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents lblIRISUser As System.Windows.Forms.Label
End Class
