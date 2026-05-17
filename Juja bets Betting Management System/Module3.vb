Imports MySql.Data.MySqlClient

Module DBConnection
    Public con As New MySqlConnection("server=localhost;userid=root;password=;database=BettingDB")
    Public LoggedInUserID As Integer

End Module
