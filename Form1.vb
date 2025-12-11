Imports System.IO
Imports System.Text.RegularExpressions
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.Button
Imports Microsoft.Data.SqlClient ' .NET 8.0 환경 


Public Class Form1


    ' 스크립트 파일명 (실행 파일과 같은 폴더에 있어야 함)
    Private Const FILE_QUEUE_SCRIPT As String = "Golf_Stand_Script.sql"
    Private Const FILE_TIME_SCRIPT As String = "Golf_Time_Script.sql"

    ' 타임제 전용 프로시저/테이블/함수 목록 (줄서기로 갈 때 삭제)
    Private TimeOnlyProcs As String() = {
        "FN_MY_RSVN_GZ_LIST_GET_ADMIN", "SP_AB_RSVN_INFO_GET_ADMIN", "SP_AB_TM_INFO_GET_ADMIN",
        "SP_AB_TM_RSVN_CANCEL_ADMIN", "SP_AB_TM_RSVN_SAVE_TIME", "SP_AB_TM_RSVN_SAVE_TIME_ADMIN",
        "SP_GET_TS_MAXTIME", "SP_GET_TS_MAXTIME_ADMIN", "SP_GET_TS_REV_YN", "SP_GET_TS_REV_YN_ADMIN",
        "SP_GOLF_TS_REV_FUNCTION", "SP_GOLF_TS_REV_FUNCTION_SUB1", "SP_GOLF_TS_REV_FUNCTION_SUB1_ADMIN",
        "SP_GOLF_TS_REV_FUNCTION_SUB2", "SP_GOLF_TS_REV_FUNCTION_SUB2_ADMIN", "SP_GOLF_TS_REV_FUNCTION_SUB3",
        "SP_GOLF_TS_REV_FUNCTION_SUB3_ADMIN", "SP_GOLF_TS_REV_FUNCTION2", "SP_GOLF_TS_REV_FUNCTION2_ADMIN",
        "SP_GOLF_TS_TIME_LIST", "SP_MY_PASS_TKT_LIST_GET_ADMIN", "SP_MY_RSVN_GZ_LIST_GET_ADMIN",
        "SP_PASS_TKT_LIST_GET_ADMIN", "SP_TS_DAILY_DATA_MOVE", "SP_TS_DAILY_DATA_MOVE_OLD"
    }

    ' 공통 프로시저 목록 (충돌 방지를 위해 삭제 후 재생성)
    Private CommonProcs As String() = {
        "SP_BASIC_INFO_GET", "SP_GET_AGENTCONFIG", "SP_GET_COMP_WORKTIME",
        "SP_GET_MBNO", "SP_GET_MBTYPE_RTN", "SP_GET_DAYINCNT_RTN", "SP_GET_SKUID_RTN", "SP_GET_SKUID_RTN2",
        "SP_AB_TM_INFO_GET", "SP_MY_PASS_TKT_LIST_GET", "SP_PASS_TKT_LIST_GET",
        "SP_AB_RSVN_INFO_GET", "SP_MY_RSVN_GZ_LIST_GET",
        "SP_AB_TM_LIST_GET", "SP_AB_TM_LIST_GET_EMPTY",
        "SP_AB_TM_RSVN_SAVE", "SP_AB_TM_RSVN_SAVE_EMPTY", "SP_AB_TM_RSVN_CANCEL",
        "USP_BUSINESS_HOURS", "USP_TRSNO"
    }


    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles Me.Load

        rdTToJ.Checked = True

        Dim iniPath As String = Application.StartupPath & "\db.ini"
        If Not File.Exists(iniPath) Then
            MsgBox("설정 파일(db.ini)이 없습니다. 프로그램을 종료합니다.")
            Application.Exit()
            Return
        End If

        Dim sServer As String = modINI.GetIni("DB", "Server", iniPath)
        Dim sDb As String = modINI.GetIni("DB", "Database", iniPath)
        Dim sId As String = modINI.GetIni("DB", "ID", iniPath)
        Dim sPw As String = modINI.GetIni("DB", "Password", iniPath)

        modDBConn.ConnectionString = $"Server={sServer};Database={sDb};User Id={sId};Password={sPw};TrustServerCertificate=True;Connect Timeout=5;"

        Dim conn As SqlConnection = modDBConn.GetConnection()
        If conn Is Nothing Then
            Application.Exit()
        Else
            modDBConn.CloseConnection(conn)
        End If


    End Sub

    Private Sub btnProcedureChg_Click(sender As Object, e As EventArgs) Handles btnProcedureChg.Click

        Dim targetScript As String = ""
        Dim confirmMsg As String = ""

        ' 모드 확인 및 설정
        If rdTToJ.Checked Then
            confirmMsg = "타석 옵션을 줄서기 방식으로 변경하시겠습니까?"
            targetScript = FILE_QUEUE_SCRIPT
        Else
            confirmMsg = "타석 옵션을 타임제 방식으로 변경하시겠습니까?"
            targetScript = FILE_TIME_SCRIPT
        End If

        ' 사용자 확인
        If MessageBox.Show(confirmMsg, "변경 확인", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then
            Return
        End If

        ' 실제 작업 수행
        ProcessScriptExecution(targetScript)

    End Sub
    ''' <summary>
    ''' 스크립트 실행 메인 로직
    ''' </summary>
    Private Sub ProcessScriptExecution(scriptFile As String)
        Dim conn As SqlConnection = Nothing
        Cursor = Cursors.WaitCursor

        Try
            ' 1. DB 연결
            conn = modDBConn.GetConnection()
            If conn Is Nothing Then Exit Sub

            ' 2. 기존 객체 삭제 (테이블 제외, 프로시저/함수만 삭제)
            DropDbObjects(conn, TimeOnlyProcs)
            DropDbObjects(conn, CommonProcs)

            ' 3. SQL 파일 읽기 및 실행 (에러 발생 수 리턴받음)
            Dim errCount As Integer = ExecuteSqlFile(conn, scriptFile)

            Cursor = Cursors.Default

            ' 결과 메시지 분기
            If errCount = 0 Then
                MessageBox.Show("설정 변경이 완료되었습니다.", "성공", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MessageBox.Show($"설정 변경이 완료되었으나 {errCount}개의 오류가 발생했습니다." & vbCrLf & "실행 폴더의 ErrorLog를 확인해주세요.", "완료 (오류 있음)", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If

        Catch ex As Exception
            Cursor = Cursors.Default
            MessageBox.Show("작업 중 치명적 오류 발생: " & ex.Message, "오류", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            modDBConn.CloseConnection(conn)
        End Try
    End Sub

    ''' <summary>
    ''' DB 객체(프로시저, 함수, 테이블) 삭제
    ''' </summary>
    Private Sub DropDbObjects(conn As SqlConnection, objList As String())

        For Each objName In objList
            Dim sql As String = $"
                IF OBJECT_ID('dbo.{objName}') IS NOT NULL 
                BEGIN
                    -- 1. 프로시저인지 확인
                    IF OBJECTPROPERTY(OBJECT_ID('dbo.{objName}'), 'IsProcedure') = 1
                    BEGIN
                        DROP PROCEDURE dbo.{objName}
                    END
                    -- 2. 테이블인지 확인 (테이블이면 삭제하지 않음)
                    ELSE IF OBJECTPROPERTY(OBJECT_ID('dbo.{objName}'), 'IsTable') = 1
                    BEGIN
                        -- 테이블은 삭제하지 않고 패스 (No Action)
                        PRINT 'Skip Table: {objName}'
                    END
                    -- 3. 나머지는 함수로 간주하고 삭제
                    ELSE
                    BEGIN
                        DROP FUNCTION dbo.{objName}
                    END
                END"

            Using cmd As New SqlCommand(sql, conn)
                cmd.ExecuteNonQuery()
            End Using
        Next

    End Sub


    ''' <summary>
    ''' SQL 파일 실행 (에러 무시하고 로그 기록)
    ''' </summary>
    Private Function ExecuteSqlFile(conn As SqlConnection, fileName As String) As Integer
        Dim filePath As String = Path.Combine(Application.StartupPath, fileName)
        Dim errorCount As Integer = 0
        Dim logFile As String = Path.Combine(Application.StartupPath, $"ErrorLog_{DateTime.Now:yyyyMMdd}.txt")

        If Not File.Exists(filePath) Then
            Throw New FileNotFoundException("스크립트 파일을 찾을 수 없습니다: " & fileName)
        End If

        ' 인코딩 (한글 깨짐 방지, 필요시 euc-kr 등으로 변경)
        Dim scriptContent As String = File.ReadAllText(filePath, System.Text.Encoding.Default)

        ' GO 문자를 기준으로 스크립트 분리
        Dim scripts As String() = Regex.Split(scriptContent, "^\s*GO\s*$", RegexOptions.IgnoreCase Or RegexOptions.Multiline)

        For Each sqlBatch In scripts
            ' 빈 줄은 무시
            If String.IsNullOrWhiteSpace(sqlBatch) Then Continue For

            Try
                Using cmd As New SqlCommand(sqlBatch, conn)
                    cmd.ExecuteNonQuery()
                End Using
            Catch ex As SqlException
                errorCount += 1

                Dim logMsg As New System.Text.StringBuilder()
                logMsg.AppendLine($"[{DateTime.Now:HH:mm:ss}] Error Number: {ex.Number}")
                logMsg.AppendLine($"Message: {ex.Message}")
                logMsg.AppendLine("--- Failed SQL Query ---")
                logMsg.AppendLine(sqlBatch.Trim())
                logMsg.AppendLine("--------------------------------------------------")
                logMsg.AppendLine()

                Try
                    File.AppendAllText(logFile, logMsg.ToString(), System.Text.Encoding.Default)
                Catch
                    ' 로그 파일 쓰기 실패는 무시
                End Try
            End Try
        Next

        Return errorCount
    End Function


End Class
