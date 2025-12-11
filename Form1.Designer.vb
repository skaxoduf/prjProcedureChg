<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        btnProcedureChg = New Button()
        rdTToJ = New RadioButton()
        rdJToT = New RadioButton()
        SuspendLayout()
        ' 
        ' btnProcedureChg
        ' 
        btnProcedureChg.Location = New Point(62, 77)
        btnProcedureChg.Name = "btnProcedureChg"
        btnProcedureChg.Size = New Size(314, 50)
        btnProcedureChg.TabIndex = 0
        btnProcedureChg.Text = "변경 하기"
        btnProcedureChg.UseVisualStyleBackColor = True
        ' 
        ' rdTToJ
        ' 
        rdTToJ.AutoSize = True
        rdTToJ.Location = New Point(62, 37)
        rdTToJ.Name = "rdTToJ"
        rdTToJ.Size = New Size(117, 19)
        rdTToJ.TabIndex = 1
        rdTToJ.TabStop = True
        rdTToJ.Text = "타석 줄서기 옵션"
        rdTToJ.UseVisualStyleBackColor = True
        ' 
        ' rdJToT
        ' 
        rdJToT.AutoSize = True
        rdJToT.Location = New Point(258, 37)
        rdJToT.Name = "rdJToT"
        rdJToT.Size = New Size(117, 19)
        rdJToT.TabIndex = 1
        rdJToT.TabStop = True
        rdJToT.Text = "타석 타임제 옵션"
        rdJToT.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(444, 179)
        Controls.Add(rdJToT)
        Controls.Add(rdTToJ)
        Controls.Add(btnProcedureChg)
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "SPAPT 타석 설정 변경"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnProcedureChg As Button
    Friend WithEvents rdTToJ As RadioButton
    Friend WithEvents rdJToT As RadioButton

End Class
