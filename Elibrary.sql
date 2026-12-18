/* ELibrary - database setup script (sample data is fictional)
   Creates the [library] database, tables, demo data and stored procedures.
   Default login for the app:  Admin / 123456
   If a database called [library] already exists, the script stops instead of changing it. */
USE [master]
GO
IF DB_ID(N'library') IS NOT NULL
BEGIN
    RAISERROR('Database [library] already exists. Rename or drop it first, then run this script again.',16,1);
    SET NOEXEC ON;
END
GO
CREATE DATABASE [library]
GO
USE [library]
GO
/****** Object:  Table [dbo].[Huazimi_Librave]    Script Date: 5/24/2025 9:11:34 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Huazimi_Librave](
	[Huazim_ID] [int] IDENTITY(1,1) NOT NULL,
	[Emri_Studentit] [nvarchar](30) NULL,
	[Numri_Personal] [int] NULL,
	[Departamenti] [nvarchar](30) NULL,
	[Numer_Kontakti] [int] NULL,
	[Email] [nvarchar](20) NULL,
	[Emri_Librit] [nvarchar](50) NULL,
	[Data_Huazimit] [date] NULL,
	[Kthe_Daten] [date] NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Kthimi_Librave]    Script Date: 5/24/2025 9:11:34 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Kthimi_Librave](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Emri_Studentit] [nvarchar](50) NULL,
	[Numri_Personal] [int] NULL,
	[Departamenti] [nvarchar](50) NULL,
	[Numer_Kontakti] [int] NULL,
	[Email] [nvarchar](50) NULL,
	[Emri_Librit] [nvarchar](100) NULL,
	[Data_Kthimit] [date] NULL,
	[Data_Huazimit] [date] NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Login]    Script Date: 5/24/2025 9:11:34 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Login](
	[Perdoruesi] [nvarchar](30) NULL,
	[Fjalekalimi] [nvarchar](25) NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[shto_libra]    Script Date: 5/24/2025 9:11:34 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[shto_libra](
	[LibriID] [int] IDENTITY(1,1) NOT NULL,
	[EmriLibrit] [nvarchar](50) NULL,
	[EmriAutorit] [nvarchar](30) NULL,
	[Grupmosha] [nvarchar](20) NULL,
	[TipiLibrit] [nvarchar](25) NULL,
	[ShtepiaBotuese] [nvarchar](40) NULL,
	[CmimiLibrit] [float] NULL
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Shto_Studente]    Script Date: 5/24/2025 9:11:34 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Shto_Studente](
	[Emri_Studentit] [nvarchar](20) NULL,
	[Numri_Personal] [int] NULL,
	[Departamenti] [nvarchar](30) NULL,
	[Numer_Kontakti] [int] NULL,
	[Email] [nvarchar](35) NULL,
	[Data_Regjistrimit] [int] NULL
) ON [PRIMARY]
GO
SET IDENTITY_INSERT [dbo].[Huazimi_Librave] ON 

INSERT [dbo].[Huazimi_Librave] ([Huazim_ID], [Emri_Studentit], [Numri_Personal], [Departamenti], [Numer_Kontakti], [Email], [Emri_Librit], [Data_Huazimit], [Kthe_Daten]) VALUES (30, N'Demo Student 1', 1000000001, N'Edukim', 40000001, N'student1@example.com', N'The Silent Pati', CAST(N'2025-05-28' AS Date), CAST(N'2025-05-30' AS Date))
INSERT [dbo].[Huazimi_Librave] ([Huazim_ID], [Emri_Studentit], [Numri_Personal], [Departamenti], [Numer_Kontakti], [Email], [Emri_Librit], [Data_Huazimit], [Kthe_Daten]) VALUES (4, N'Test Emri', 123456, N'Shkenca Kompjuterike', 44123456, N'student2@example.com', N'1984', CAST(N'2024-05-21' AS Date), NULL)
INSERT [dbo].[Huazimi_Librave] ([Huazim_ID], [Emri_Studentit], [Numri_Personal], [Departamenti], [Numer_Kontakti], [Email], [Emri_Librit], [Data_Huazimit], [Kthe_Daten]) VALUES (22, N'Test Emri', 12345678, N'Test Dep', 123456, N'student3@example.com', N'Libri 1', CAST(N'2024-05-21' AS Date), NULL)
INSERT [dbo].[Huazimi_Librave] ([Huazim_ID], [Emri_Studentit], [Numri_Personal], [Departamenti], [Numer_Kontakti], [Email], [Emri_Librit], [Data_Huazimit], [Kthe_Daten]) VALUES (27, N'Demo Student 2', 1000000002, N'Shkenca Kompjuterike', 40000002, N'student4@example.com', N'Pallati i Endrr', CAST(N'2025-05-23' AS Date), NULL)
INSERT [dbo].[Huazimi_Librave] ([Huazim_ID], [Emri_Studentit], [Numri_Personal], [Departamenti], [Numer_Kontakti], [Email], [Emri_Librit], [Data_Huazimit], [Kthe_Daten]) VALUES (28, N'Demo Student 2', 1000000002, N'Shkenca Kompjuterike', 40000002, N'student4@example.com', N'Alkimisti', CAST(N'2025-05-23' AS Date), NULL)
INSERT [dbo].[Huazimi_Librave] ([Huazim_ID], [Emri_Studentit], [Numri_Personal], [Departamenti], [Numer_Kontakti], [Email], [Emri_Librit], [Data_Huazimit], [Kthe_Daten]) VALUES (29, N'Demo Student 5', 1000000005, N'Mjeksi e Pergjithshme', 40000005, N'student5@example.com', N'1984', CAST(N'2025-05-24' AS Date), NULL)
SET IDENTITY_INSERT [dbo].[Huazimi_Librave] OFF
SET IDENTITY_INSERT [dbo].[Kthimi_Librave] ON 

INSERT [dbo].[Kthimi_Librave] ([Id], [Emri_Studentit], [Numri_Personal], [Departamenti], [Numer_Kontakti], [Email], [Emri_Librit], [Data_Kthimit], [Data_Huazimit]) VALUES (1, N'Demo Student 6', 1000000006, N'Arkitekture', 12345678, N'student6@example.com', N'Zgjimi', CAST(N'2025-05-25' AS Date), CAST(N'2025-05-10' AS Date))
INSERT [dbo].[Kthimi_Librave] ([Id], [Emri_Studentit], [Numri_Personal], [Departamenti], [Numer_Kontakti], [Email], [Emri_Librit], [Data_Kthimit], [Data_Huazimit]) VALUES (2, N'Demo Student 7', 1000000007, N'Inxhinieri', 12345678, N'student7@example.com', N'Algoritmet', CAST(N'2025-05-22' AS Date), CAST(N'2025-05-01' AS Date))
INSERT [dbo].[Kthimi_Librave] ([Id], [Emri_Studentit], [Numri_Personal], [Departamenti], [Numer_Kontakti], [Email], [Emri_Librit], [Data_Kthimit], [Data_Huazimit]) VALUES (3, N'Demo Student 8', 1000000008, N'Arti Muzikor', 40000006, N'student8@example.com', N'Teoria Muzikore', CAST(N'2025-05-27' AS Date), CAST(N'2025-05-07' AS Date))
INSERT [dbo].[Kthimi_Librave] ([Id], [Emri_Studentit], [Numri_Personal], [Departamenti], [Numer_Kontakti], [Email], [Emri_Librit], [Data_Kthimit], [Data_Huazimit]) VALUES (4, N'Demo Student 1', 1000000001, N'Edukim', 40000001, N'student1@example.com', N'The Silent Pati', CAST(N'2025-05-28' AS Date), CAST(N'2025-06-11' AS Date))
INSERT [dbo].[Kthimi_Librave] ([Id], [Emri_Studentit], [Numri_Personal], [Departamenti], [Numer_Kontakti], [Email], [Emri_Librit], [Data_Kthimit], [Data_Huazimit]) VALUES (5, N'Demo Student 2', 1000000002, N'Shkenca Kompjuterike', 40000002, N'student4@example.com', N'Alkimisti', CAST(N'2025-05-31' AS Date), CAST(N'2025-05-23' AS Date))
SET IDENTITY_INSERT [dbo].[Kthimi_Librave] OFF
INSERT [dbo].[Login] ([Perdoruesi], [Fjalekalimi]) VALUES (N'Admin', N'123456')
SET IDENTITY_INSERT [dbo].[shto_libra] ON 

INSERT [dbo].[shto_libra] ([LibriID], [EmriLibrit], [EmriAutorit], [Grupmosha], [TipiLibrit], [ShtepiaBotuese], [CmimiLibrit]) VALUES (1, N'Mos u dorëzo', N'Petrit Ruka', N'15+', N'Poezi motivuese', N'Botimet Toena', 9.9899997711181641)
INSERT [dbo].[shto_libra] ([LibriID], [EmriLibrit], [EmriAutorit], [Grupmosha], [TipiLibrit], [ShtepiaBotuese], [CmimiLibrit]) VALUES (2, N'Pallati i Endrrave', N'Ismail Kadare', N'18+', N'Roman Politik', N'Naimi', 10)
INSERT [dbo].[shto_libra] ([LibriID], [EmriLibrit], [EmriAutorit], [Grupmosha], [TipiLibrit], [ShtepiaBotuese], [CmimiLibrit]) VALUES (3, N'1984', N'George Orwell', N'16+', N'Roman Filozofik', N'Harvill Secker', 23.5)
INSERT [dbo].[shto_libra] ([LibriID], [EmriLibrit], [EmriAutorit], [Grupmosha], [TipiLibrit], [ShtepiaBotuese], [CmimiLibrit]) VALUES (4, N'Alkimisti', N'Paulo Coelo', N'14+', N'Roman Motivues', N'Pegi', 9)
INSERT [dbo].[shto_libra] ([LibriID], [EmriLibrit], [EmriAutorit], [Grupmosha], [TipiLibrit], [ShtepiaBotuese], [CmimiLibrit]) VALUES (5, N'The Silent Patiant', N'Alex Michaelides', N'18+', N'Roman Triller', N'Celadon ', 15)
INSERT [dbo].[shto_libra] ([LibriID], [EmriLibrit], [EmriAutorit], [Grupmosha], [TipiLibrit], [ShtepiaBotuese], [CmimiLibrit]) VALUES (6, N'IT', N'Stephan King', N'18+', N'Roman Horror', N'Scribner', 18.200000762939453)
INSERT [dbo].[shto_libra] ([LibriID], [EmriLibrit], [EmriAutorit], [Grupmosha], [TipiLibrit], [ShtepiaBotuese], [CmimiLibrit]) VALUES (7, N'Zgjimi', N'Kate Chopin', N'16+', N'Roman Klasik', N'Toena', 12)
INSERT [dbo].[shto_libra] ([LibriID], [EmriLibrit], [EmriAutorit], [Grupmosha], [TipiLibrit], [ShtepiaBotuese], [CmimiLibrit]) VALUES (8, N'Zgjimi', N'Kate Chopin', N'16+', N'Roman Klasik', N'Toena', 12)
INSERT [dbo].[shto_libra] ([LibriID], [EmriLibrit], [EmriAutorit], [Grupmosha], [TipiLibrit], [ShtepiaBotuese], [CmimiLibrit]) VALUES (9, N'Plaku dhe Deti', N'Ernest Hemingway', N'50+', N'Novele Boterore', N'Fan Noli', 5)
SET IDENTITY_INSERT [dbo].[shto_libra] OFF
INSERT [dbo].[Shto_Studente] ([Emri_Studentit], [Numri_Personal], [Departamenti], [Numer_Kontakti], [Email], [Data_Regjistrimit]) VALUES (N'Demo Student 2', 1000000002, N'Shkenca Kompjuterike', 40000002, N'student9@example.com', 2023)
INSERT [dbo].[Shto_Studente] ([Emri_Studentit], [Numri_Personal], [Departamenti], [Numer_Kontakti], [Email], [Data_Regjistrimit]) VALUES (N'Demo Student 3', 1000000003, N'Juridik', 40000003, N'student10@example.com', 2024)
INSERT [dbo].[Shto_Studente] ([Emri_Studentit], [Numri_Personal], [Departamenti], [Numer_Kontakti], [Email], [Data_Regjistrimit]) VALUES (N'Demo Student 4', 1000000004, N'Edukim', 400000004, N'student11@example.com', 2025)
INSERT [dbo].[Shto_Studente] ([Emri_Studentit], [Numri_Personal], [Departamenti], [Numer_Kontakti], [Email], [Data_Regjistrimit]) VALUES (N'Demo Student 5', 1000000005, N'Mjeksi e Pergjithshme', 40000005, N'student12@example.com', 2023)
INSERT [dbo].[Shto_Studente] ([Emri_Studentit], [Numri_Personal], [Departamenti], [Numer_Kontakti], [Email], [Data_Regjistrimit]) VALUES (N'Demo Student 5', 1000000005, N'Mjeksi e Pergjithshme', 40000005, N'', 2023)
INSERT [dbo].[Shto_Studente] ([Emri_Studentit], [Numri_Personal], [Departamenti], [Numer_Kontakti], [Email], [Data_Regjistrimit]) VALUES (N'Demo Student 5', 1000000005, N'Mjeksi e Pergjithshme', 40000005, N'', 2023)
INSERT [dbo].[Shto_Studente] ([Emri_Studentit], [Numri_Personal], [Departamenti], [Numer_Kontakti], [Email], [Data_Regjistrimit]) VALUES (N'Demo Student 5', 1000000005, N'', 40000005, N'', 2023)
INSERT [dbo].[Shto_Studente] ([Emri_Studentit], [Numri_Personal], [Departamenti], [Numer_Kontakti], [Email], [Data_Regjistrimit]) VALUES (N'', 1000000005, N'', 40000005, N'', 2023)
INSERT [dbo].[Shto_Studente] ([Emri_Studentit], [Numri_Personal], [Departamenti], [Numer_Kontakti], [Email], [Data_Regjistrimit]) VALUES (N'Demo Student 1', 1000000001, N'Edukim', 40000001, N'student1@example.com', 2018)
/****** Object:  StoredProcedure [dbo].[Perditeso_HuazoLibra]    Script Date: 5/24/2025 9:11:34 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create Procedure [dbo].[Perditeso_HuazoLibra]
	@ID Nvarchar(30),
	@Kthe_Daten Nvarchar(30)
	AS
	BEGIN
		Update  Huazimi_Librave set Kthe_Daten = @Kthe_Daten
		where Huazim_ID = @ID

	END






















GO
/****** Object:  StoredProcedure [dbo].[Raportet]    Script Date: 5/24/2025 9:11:34 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[Raportet]
    @raporti NVARCHAR(50),
    @emriLibrit NVARCHAR(100) = NULL
AS
BEGIN
    IF @raporti = 'Huazimi'
    BEGIN
        SELECT * FROM Huazimi_Librave
        WHERE @emriLibrit IS NULL OR Emri_Librit LIKE '%' + @emriLibrit + '%'
    END
    ELSE IF @raporti = 'Kthimi'
    BEGIN
        SELECT * FROM Kthimi_Librave
        WHERE @emriLibrit IS NULL OR Emri_Librit LIKE '%' + @emriLibrit + '%'
    END
END
GO
/****** Object:  StoredProcedure [dbo].[ShfaqHuazimLibrash]    Script Date: 5/24/2025 9:11:34 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[ShfaqHuazimLibrash]
    @Numri_Personal INT
AS
BEGIN
    IF (@Numri_Personal = 0)
    BEGIN
        SELECT * FROM Huazimi_Librave
    END
    ELSE
    BEGIN
        SELECT * FROM Huazimi_Librave 
        WHERE Numri_Personal = @Numri_Personal 
        AND (Kthe_Daten IS NULL OR Kthe_Daten = '')
    END
END
GO
/****** Object:  StoredProcedure [dbo].[ShfaqStudente]    Script Date: 5/24/2025 9:11:34 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[ShfaqStudente]
    @Numri_Personal INT
AS
BEGIN
    SELECT Emri_Studentit, Numri_Personal, Departamenti, Numer_Kontakti, Email
    FROM Shto_Studente
    WHERE Numri_Personal = @Numri_Personal
END
GO
/****** Object:  StoredProcedure [dbo].[ShfletoLibra]    Script Date: 5/24/2025 9:11:34 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE procedure [dbo].[ShfletoLibra]
@EmriLibrit Nvarchar(30)
AS
BEGIN
	If (@EmriLibrit = '')
	BEGIN 
		Select * from shto_libra
	END
	ELSE
	BEGIN
		Select * from shto_libra Where EmriLibrit = @EmriLibrit

	END
END
GO
/****** Object:  StoredProcedure [dbo].[sp_HuazoLibra]    Script Date: 5/24/2025 9:11:34 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create procedure [dbo].[sp_HuazoLibra]
AS
BEGIN
	Select  EmriLibrit from dbo.shto_libra
END
GO
/****** Object:  StoredProcedure [dbo].[sp_KtheLibrin]    Script Date: 5/24/2025 9:11:34 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[sp_KtheLibrin]
	@ID int,
	@Data_Kthimit Nvarchar(50)
AS
BEGIN
	INSERT INTO Kthimi_Librave(
      Emri_Studentit
      ,Numri_Personal
      ,Departamenti
      ,Numer_Kontakti
      ,Email
      ,Emri_Librit
      ,Data_Kthimit
      ,Data_Huazimit)
	SELECT 
		[Emri_Studentit]
		,[Numri_Personal]
		,[Departamenti]
		,[Numer_Kontakti]
		,[Email]
		,[Emri_Librit]
		,@Data_Kthimit as Data_Kthimit
		,[Data_Huazimit]
	FROM Huazimi_Librave
	WHERE Huazim_ID = @ID;
END
GO
/****** Object:  StoredProcedure [dbo].[sp_login]    Script Date: 5/24/2025 9:11:34 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create procedure [dbo].[sp_login]
@Perdoruesi nvarchar(20),
@Fjalekalimi nvarchar(20)
AS
Begin
	Select * from login where Perdoruesi = @Perdoruesi
	and Fjalekalimi = @Fjalekalimi
END





GO
/****** Object:  StoredProcedure [dbo].[SP_Shto_Libra]    Script Date: 5/24/2025 9:11:34 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[SP_Shto_Libra]
    @Emri_Studentit nvarchar(60),
    @Numri_Personal int,
    @Departamenti nvarchar(60),
    @Numer_Kontakti int,
    @Email nvarchar(40),
    @Emri_Librit nvarchar(100),
    @Data_Huazimit nvarchar(40)
AS
BEGIN
    INSERT INTO Huazimi_Librave(Emri_Studentit, Numri_Personal, Departamenti, Numer_Kontakti, Email, Emri_Librit, Data_Huazimit)
    VALUES (@Emri_Studentit, @Numri_Personal, @Departamenti, @Numer_Kontakti, @Email, @Emri_Librit, @Data_Huazimit)
END
GO
/****** Object:  StoredProcedure [dbo].[sp_Shto_Studente]    Script Date: 5/24/2025 9:11:34 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
Create procedure [dbo].[sp_Shto_Studente]
	@Emri_Studentit Nvarchar(20),
	@Numri_Personal INT,
	@Departamenti Nvarchar(30),
	@Numer_Kontakti INT,
	@Email Nvarchar(35),
	@Data_Regjistrimit INT
	AS 
	BEGIN
		INSERT INTO Shto_Studente (Emri_Studentit,Numri_Personal,Departamenti,Numer_Kontakti,Email,Data_Regjistrimit)
		VALUES
		(@Emri_Studentit,@Numri_Personal,@Departamenti,@Numer_Kontakti,@Email,@Data_Regjistrimit)
	END
GO
/****** Object:  StoredProcedure [dbo].[sp_ShtoHuazimLibrash]    Script Date: 5/24/2025 9:11:34 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_ShtoHuazimLibrash]
	@Emri_Studentit Nvarchar(30),
	@Numri_Personal INT,
	@Departamenti Nvarchar(30),
	@Numer_Kontakti INT,
	@Email Nvarchar(20),
	@Emri_Librit Nvarchar(15),
	@Data_Huazimit DATE

AS
BEGIN
    Insert into Huazimi_Librave
	( 
		Emri_Studentit ,
		Numri_Personal ,
		Departamenti ,
		Numer_Kontakti ,
		Email ,
		Emri_Librit ,
		Data_Huazimit
	)
	VALUES
	(
		@Emri_Studentit, 
		@Numri_Personal, 
		@Departamenti, 
		@Numer_Kontakti ,
		@Email,
		@Emri_Librit,
		@Data_Huazimit
	)
END
GO
/****** Object:  StoredProcedure [dbo].[sp_ShtoLiber]    Script Date: 5/24/2025 9:11:34 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[sp_ShtoLiber]
    @EmriLibrit NVARCHAR(100),
    @EmriAutorit NVARCHAR(100),
    @Grupmosha NVARCHAR(50),
    @TipiLibrit NVARCHAR(50),
    @ShtepiaBotuese NVARCHAR(100),
    @CmimiLibrit FLOAT
AS
BEGIN
    INSERT INTO shto_libra (EmriLibrit, EmriAutorit, Grupmosha, TipiLibrit, ShtepiaBotuese, CmimiLibrit)
    VALUES (@EmriLibrit, @EmriAutorit, @Grupmosha, @TipiLibrit, @ShtepiaBotuese, @CmimiLibrit)
END
GO
EXEC sys.sp_addextendedproperty @name=N'Admin', @value=N'' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'Login', @level2type=N'COLUMN'student13@example.com'Perdoruesi'
GO
EXEC sys.sp_addextendedproperty @name=N'123456', @value=N'' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'TABLE',@level1name=N'Login', @level2type=N'COLUMN'student13@example.com'Fjalekalimi'
GO
USE [master]
GO
ALTER DATABASE [library] SET  READ_WRITE 
GO

SET NOEXEC OFF
GO
