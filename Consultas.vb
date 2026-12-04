Imports System.Data
Imports Npgsql

' Clase encargada de las CONSULTAS (SELECT) a la base de datos
Public Class Consultas

    ' Devuelve todos los alumnos en una tabla en memoria (DataTable) para mostrarla en la cuadricula
    Public Shared Function ObtenerAlumnos() As DataTable
        Dim tabla As New DataTable()

        Using con As NpgsqlConnection = Conexion.Crear()
            con.Open()
            Dim sql As String = "SELECT id_alumno, nombre, correo, promedio, creditos_aprobados, estado " &
                                "FROM alumno ORDER BY id_alumno"
            Using da As New NpgsqlDataAdapter(sql, con)
                da.Fill(tabla) ' ejecuta el SELECT y llena la tabla en memoria
            End Using
        End Using

        Return tabla
    End Function

    ' Cuenta cuantas inscripciones tiene un alumno (se usa antes de eliminar)
    Public Shared Function ContarInscripcionesDeAlumno(idAlumno As Integer) As Integer
        Using con As NpgsqlConnection = Conexion.Crear()
            con.Open()
            Using cmd As New NpgsqlCommand("SELECT COUNT(*) FROM inscripcion WHERE id_alumno = @id", con)
                cmd.Parameters.AddWithValue("@id", idAlumno)
                Return CInt(cmd.ExecuteScalar())
            End Using
        End Using
    End Function


    ' Devuelve todas las materias
    Public Shared Function ObtenerMaterias() As DataTable
        Dim tabla As New DataTable()

        Using con As NpgsqlConnection = Conexion.Crear()
            con.Open()
            Dim sql As String = "SELECT id_materia, nombre, creditos FROM materia ORDER BY id_materia"
            Using da As New NpgsqlDataAdapter(sql, con)
                da.Fill(tabla)
            End Using
        End Using

        Return tabla
    End Function

    ' Cuenta cuantas inscripciones tiene una materia (se usa antes de eliminarla)
    Public Shared Function ContarInscripcionesDeMateria(idMateria As Integer) As Integer
        Using con As NpgsqlConnection = Conexion.Crear()
            con.Open()
            Using cmd As New NpgsqlCommand("SELECT COUNT(*) FROM inscripcion WHERE id_materia = @id", con)
                cmd.Parameters.AddWithValue("@id", idMateria)
                Return CInt(cmd.ExecuteScalar())
            End Using
        End Using
    End Function

    ' Devuelve las inscripciones con los nombres del alumno y la materia (JOIN).
    ' El estado lo calcula la funcion fn_estado_calificacion
    Public Shared Function ObtenerInscripciones() As DataTable
        Dim tabla As New DataTable()

        Using con As NpgsqlConnection = Conexion.Crear()
            con.Open()
            Dim sql As String = "SELECT i.id_alumno, a.nombre AS alumno, i.id_materia, m.nombre AS materia, " &
                                "i.calificacion, fn_estado_calificacion(i.calificacion) AS estado " &
                                "FROM inscripcion i " &
                                "JOIN alumno a ON a.id_alumno = i.id_alumno " &
                                "JOIN materia m ON m.id_materia = i.id_materia " &
                                "ORDER BY a.nombre, m.nombre"
            Using da As New NpgsqlDataAdapter(sql, con)
                da.Fill(tabla)
            End Using
        End Using

        Return tabla
    End Function

    ' Ejecuta un SELECT sin parametros y devuelve el resultado en un DataTable
    Private Shared Function EjecutarConsulta(sql As String) As DataTable
        Dim tabla As New DataTable()

        Using con As NpgsqlConnection = Conexion.Crear()
            con.Open()
            Using da As New NpgsqlDataAdapter(sql, con)
                da.Fill(tabla)
            End Using
        End Using

        Return tabla
    End Function

    ' Consulta sobre la VISTA vw_inscripciones_detalle
    Public Shared Function ObtenerVistaInscripciones() As DataTable
        Return EjecutarConsulta("SELECT * FROM vw_inscripciones_detalle ORDER BY alumno, materia")
    End Function

    ' Usa la FUNCION fn_promedio_alumno directamente dentro del SELECT
    Public Shared Function ObtenerPromediosPorFuncion() As DataTable
        Return EjecutarConsulta("SELECT id_alumno, nombre, fn_promedio_alumno(id_alumno) AS promedio " &
                                "FROM alumno ORDER BY nombre")
    End Function

    ' Registros que guardan los TRIGGERS 1 y 3, los mas recientes primero
    Public Shared Function ObtenerBitacora() As DataTable
        Return EjecutarConsulta("SELECT * FROM bitacora ORDER BY id_bitacora DESC")
    End Function

    ' Registros que guarda el TRIGGER 4 al borrar inscripciones
    Public Shared Function ObtenerHistorial() As DataTable
        Return EjecutarConsulta("SELECT * FROM historial_calificaciones ORDER BY id_historial DESC")
    End Function

End Class
