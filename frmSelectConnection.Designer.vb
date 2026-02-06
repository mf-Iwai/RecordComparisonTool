<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSelectConnection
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.cmbRegisterName = New System.Windows.Forms.ComboBox()
        Me.cmdCancel = New System.Windows.Forms.Button()
        Me.lblCachePassWord = New System.Windows.Forms.Label()
        Me.txtCachePassWord = New System.Windows.Forms.MaskedTextBox()
        Me.lblCacheUser = New System.Windows.Forms.Label()
        Me.lblCacheNameSpace = New System.Windows.Forms.Label()
        Me.lblCacheServer = New System.Windows.Forms.Label()
        Me.lblCachePort = New System.Windows.Forms.Label()
        Me.txtCacheServer = New System.Windows.Forms.TextBox()
        Me.txtCacheUser = New System.Windows.Forms.TextBox()
        Me.txtCacheNameSpace = New System.Windows.Forms.TextBox()
        Me.txtCachePort = New System.Windows.Forms.TextBox()
        Me.cmdConnectCache = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("MS UI Gothic", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1.Location = New System.Drawing.Point(4, 12)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(43, 16)
        Me.Label1.TabIndex = 38
        Me.Label1.Text = "SET:"
        '
        'cmbRegisterName
        '
        Me.cmbRegisterName.FormattingEnabled = True
        Me.cmbRegisterName.Location = New System.Drawing.Point(53, 12)
        Me.cmbRegisterName.Name = "cmbRegisterName"
        Me.cmbRegisterName.Size = New System.Drawing.Size(159, 20)
        Me.cmbRegisterName.TabIndex = 0
        '
        'cmdCancel
        '
        Me.cmdCancel.BackColor = System.Drawing.Color.Transparent
        Me.cmdCancel.Location = New System.Drawing.Point(224, 75)
        Me.cmdCancel.Name = "cmdCancel"
        Me.cmdCancel.Size = New System.Drawing.Size(107, 37)
        Me.cmdCancel.TabIndex = 7
        Me.cmdCancel.Text = "Cancel"
        Me.cmdCancel.UseVisualStyleBackColor = False
        '
        'lblCachePassWord
        '
        Me.lblCachePassWord.AutoSize = True
        Me.lblCachePassWord.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblCachePassWord.Location = New System.Drawing.Point(4, 122)
        Me.lblCachePassWord.Name = "lblCachePassWord"
        Me.lblCachePassWord.Size = New System.Drawing.Size(76, 13)
        Me.lblCachePassWord.TabIndex = 35
        Me.lblCachePassWord.Text = "PassWord   :"
        '
        'txtCachePassWord
        '
        Me.txtCachePassWord.Location = New System.Drawing.Point(85, 120)
        Me.txtCachePassWord.Name = "txtCachePassWord"
        Me.txtCachePassWord.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtCachePassWord.Size = New System.Drawing.Size(127, 19)
        Me.txtCachePassWord.TabIndex = 5
        '
        'lblCacheUser
        '
        Me.lblCacheUser.AutoSize = True
        Me.lblCacheUser.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblCacheUser.Location = New System.Drawing.Point(4, 101)
        Me.lblCacheUser.Name = "lblCacheUser"
        Me.lblCacheUser.Size = New System.Drawing.Size(76, 13)
        Me.lblCacheUser.TabIndex = 32
        Me.lblCacheUser.Text = "User          :"
        '
        'lblCacheNameSpace
        '
        Me.lblCacheNameSpace.AutoSize = True
        Me.lblCacheNameSpace.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblCacheNameSpace.Location = New System.Drawing.Point(4, 80)
        Me.lblCacheNameSpace.Name = "lblCacheNameSpace"
        Me.lblCacheNameSpace.Size = New System.Drawing.Size(75, 13)
        Me.lblCacheNameSpace.TabIndex = 33
        Me.lblCacheNameSpace.Text = "NameSpace:"
        '
        'lblCacheServer
        '
        Me.lblCacheServer.AutoSize = True
        Me.lblCacheServer.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblCacheServer.Location = New System.Drawing.Point(4, 38)
        Me.lblCacheServer.Name = "lblCacheServer"
        Me.lblCacheServer.Size = New System.Drawing.Size(76, 13)
        Me.lblCacheServer.TabIndex = 31
        Me.lblCacheServer.Text = "Server       :"
        '
        'lblCachePort
        '
        Me.lblCachePort.AutoSize = True
        Me.lblCachePort.Font = New System.Drawing.Font("MS UI Gothic", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.lblCachePort.Location = New System.Drawing.Point(4, 59)
        Me.lblCachePort.Name = "lblCachePort"
        Me.lblCachePort.Size = New System.Drawing.Size(75, 13)
        Me.lblCachePort.TabIndex = 30
        Me.lblCachePort.Text = "Port          :"
        '
        'txtCacheServer
        '
        Me.txtCacheServer.Location = New System.Drawing.Point(85, 36)
        Me.txtCacheServer.Name = "txtCacheServer"
        Me.txtCacheServer.Size = New System.Drawing.Size(127, 19)
        Me.txtCacheServer.TabIndex = 1
        '
        'txtCacheUser
        '
        Me.txtCacheUser.Location = New System.Drawing.Point(85, 99)
        Me.txtCacheUser.Name = "txtCacheUser"
        Me.txtCacheUser.Size = New System.Drawing.Size(127, 19)
        Me.txtCacheUser.TabIndex = 4
        '
        'txtCacheNameSpace
        '
        Me.txtCacheNameSpace.Location = New System.Drawing.Point(85, 77)
        Me.txtCacheNameSpace.Name = "txtCacheNameSpace"
        Me.txtCacheNameSpace.Size = New System.Drawing.Size(127, 19)
        Me.txtCacheNameSpace.TabIndex = 3
        '
        'txtCachePort
        '
        Me.txtCachePort.Location = New System.Drawing.Point(85, 56)
        Me.txtCachePort.Name = "txtCachePort"
        Me.txtCachePort.Size = New System.Drawing.Size(127, 19)
        Me.txtCachePort.TabIndex = 2
        '
        'cmdConnectCache
        '
        Me.cmdConnectCache.BackColor = System.Drawing.Color.Transparent
        Me.cmdConnectCache.Location = New System.Drawing.Point(224, 9)
        Me.cmdConnectCache.Name = "cmdConnectCache"
        Me.cmdConnectCache.Size = New System.Drawing.Size(107, 50)
        Me.cmdConnectCache.TabIndex = 6
        Me.cmdConnectCache.Text = "Connect"
        Me.cmdConnectCache.UseVisualStyleBackColor = False
        '
        'frmSelectConnection
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ScrollBar
        Me.ClientSize = New System.Drawing.Size(338, 144)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.cmbRegisterName)
        Me.Controls.Add(Me.cmdCancel)
        Me.Controls.Add(Me.lblCachePassWord)
        Me.Controls.Add(Me.txtCachePassWord)
        Me.Controls.Add(Me.lblCacheUser)
        Me.Controls.Add(Me.lblCacheNameSpace)
        Me.Controls.Add(Me.lblCacheServer)
        Me.Controls.Add(Me.lblCachePort)
        Me.Controls.Add(Me.txtCacheServer)
        Me.Controls.Add(Me.txtCacheUser)
        Me.Controls.Add(Me.txtCacheNameSpace)
        Me.Controls.Add(Me.txtCachePort)
        Me.Controls.Add(Me.cmdConnectCache)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmSelectConnection"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Connect Setting"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents cmbRegisterName As System.Windows.Forms.ComboBox
    Friend WithEvents cmdCancel As System.Windows.Forms.Button
    Friend WithEvents lblCachePassWord As System.Windows.Forms.Label
    Friend WithEvents txtCachePassWord As System.Windows.Forms.MaskedTextBox
    Friend WithEvents lblCacheUser As System.Windows.Forms.Label
    Friend WithEvents lblCacheNameSpace As System.Windows.Forms.Label
    Friend WithEvents lblCacheServer As System.Windows.Forms.Label
    Friend WithEvents lblCachePort As System.Windows.Forms.Label
    Friend WithEvents txtCacheServer As System.Windows.Forms.TextBox
    Friend WithEvents txtCacheUser As System.Windows.Forms.TextBox
    Friend WithEvents txtCacheNameSpace As System.Windows.Forms.TextBox
    Friend WithEvents txtCachePort As System.Windows.Forms.TextBox
    Friend WithEvents cmdConnectCache As System.Windows.Forms.Button
End Class
