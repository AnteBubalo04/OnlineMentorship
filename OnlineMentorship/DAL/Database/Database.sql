SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;

/* =========================
   CREATE TABLES
   ========================= */

CREATE TABLE [dbo].[VrstaDjelatnosti](
    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Naziv] NVARCHAR(100) NOT NULL
);

CREATE TABLE [dbo].[Podrucje](
    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Naziv] NVARCHAR(100) NOT NULL,
    [VrstaDjelatnostiId] INT NULL,
    [Opis] NVARCHAR(1000) NULL
);

CREATE TABLE [dbo].[Mentor](
    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Ime] NVARCHAR(100) NULL,
    [Prezime] NVARCHAR(100) NULL,
    [Email] NVARCHAR(100) NULL,
    [VrstaDjelatnostiId] INT NULL,
    [Opis] NVARCHAR(MAX) NULL
);

CREATE TABLE [dbo].[Korisnik](
    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Ime] NVARCHAR(100) NULL,
    [Prezime] NVARCHAR(100) NULL,
    [Email] NVARCHAR(100) NULL,
    [Lozinka] NVARCHAR(MAX) NULL,
    [Uloga] NVARCHAR(50) NULL
);

CREATE TABLE [dbo].[Konzultacija](
    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [KorisnikId] INT NULL,
    [MentorId] INT NULL,
    [DatumVrijeme] DATETIME NULL,
    [URLSesije] NVARCHAR(255) NULL,
    [Status] INT NOT NULL,
    [Opis] NVARCHAR(MAX) NULL,
    [Napomena] NVARCHAR(MAX) NULL
);

CREATE TABLE [dbo].[MentorPodrucje](
    [MentorId] INT NOT NULL,
    [PodrucjeId] INT NOT NULL,
    CONSTRAINT [PK_MentorPodrucje] PRIMARY KEY ([MentorId],[PodrucjeId])
);

CREATE TABLE [dbo].[OcjenaKonzultacije](
    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [KonzultacijaId] INT NULL,
    [Ocjena] INT NULL,
    [Komentar] NVARCHAR(500) NULL
);

CREATE TABLE [dbo].[Logs](
    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Timestamp] DATETIME NOT NULL CONSTRAINT [DF_Logs_Timestamp] DEFAULT(GETDATE()),
    [Level] NVARCHAR(20) NOT NULL,
    [Message] NVARCHAR(MAX) NOT NULL
);

/* =========================
   FOREIGN KEYS
   ========================= */

ALTER TABLE [dbo].[Podrucje]
  ADD CONSTRAINT [FK_Podrucje_VrstaDjelatnosti]
  FOREIGN KEY ([VrstaDjelatnostiId]) REFERENCES [dbo].[VrstaDjelatnosti]([Id]);

ALTER TABLE [dbo].[Mentor]
  ADD CONSTRAINT [FK_Mentor_VrstaDjelatnosti]
  FOREIGN KEY ([VrstaDjelatnostiId]) REFERENCES [dbo].[VrstaDjelatnosti]([Id]);

ALTER TABLE [dbo].[Konzultacija]
  ADD CONSTRAINT [FK_Konzultacija_Korisnik]
  FOREIGN KEY ([KorisnikId]) REFERENCES [dbo].[Korisnik]([Id]);

ALTER TABLE [dbo].[Konzultacija]
  ADD CONSTRAINT [FK_Konzultacija_Mentor]
  FOREIGN KEY ([MentorId]) REFERENCES [dbo].[Mentor]([Id]);

ALTER TABLE [dbo].[MentorPodrucje]
  ADD CONSTRAINT [FK_MentorPodrucje_Mentor]
  FOREIGN KEY ([MentorId]) REFERENCES [dbo].[Mentor]([Id]);

ALTER TABLE [dbo].[MentorPodrucje]
  ADD CONSTRAINT [FK_MentorPodrucje_Podrucje]
  FOREIGN KEY ([PodrucjeId]) REFERENCES [dbo].[Podrucje]([Id]);

ALTER TABLE [dbo].[OcjenaKonzultacije]
  ADD CONSTRAINT [FK_OcjenaKonzultacije_Konzultacija]
  FOREIGN KEY ([KonzultacijaId]) REFERENCES [dbo].[Konzultacija]([Id]);

/* =========================
   SEED DATA (ISPRAVAN REDOSLIJED)
   1) VrstaDjelatnosti
   2) Korisnik
   3) Mentor
   4) Podrucje
   5) MentorPodrucje
   ========================= */

SET IDENTITY_INSERT [dbo].[VrstaDjelatnosti] ON;

INSERT [dbo].[VrstaDjelatnosti] ([Id], [Naziv]) VALUES
(7,  N'Programiranje'),
(8,  N'Dizajn'),
(9,  N'IT Savjetovanje'),
(10, N'Data Science'),
(11, N'Digitalni Marketing');

SET IDENTITY_INSERT [dbo].[VrstaDjelatnosti] OFF;


SET IDENTITY_INSERT [dbo].[Korisnik] ON;

INSERT [dbo].[Korisnik] ([Id], [Ime], [Prezime], [Email], [Lozinka], [Uloga]) VALUES
(10, N'Ana', N'Peric', N'ana.peric@example.com', N'GQbU5GsWT7toSe86TvBcP1koh/s2S3MwPNJImsP9Eus=', N'Mentor'),
(11, N'Ivan', N'Horvat', N'ivan.horvat@example.com', N'rgGT9AcXzOt2BOu9BI+0KcIijYI6bnJThZhGiNGF69k=', N'Mentor'),
(12, N'Diana', N'Bubalo', N'di.bubalo@gmail.com', N'jOpPR2aNaftetGmcDloiq3yLCbmeJJ/IO8rjKEl4WKY=', N'Korisnik'),
(13, N'Marko', N'Kovač', N'antebubalo39@gmail.com', N'dzAe0ozPnvZiE+jagrYxbArpr5eykTxe+giEhopa/sM=', N'Mentor'),
(14, N'admin', N'admin', N'admin@gmail.com', N'JAvlGPq9JyTdtvBO6x2llnRI1+gxwIyPqCKAn3THIKk=', N'Korisnik'),
(15, N'ante', N'bubalo', N'antebubalo@gmail.com', N'GRkzX+3yzeUEeALb8k7VCranQHlsLI7dcUSetaE5iFc=', N'Korisnik'),
(16, N'maja', N'bubalo', N'majabubalo@gmail.com', N'vEBut/aTvlPYxeFaasVfeEooLrUMdsZ3C4zuSE+7HuY=', N'Mentor'),
(17, N'ana', N'anic', N'anaanic@gmail.com', N'bz71Ztzuk2A/AFHmO1YBR/r3gJ1k19b8TaoCxSSnBpA=', N'Mentor'),
(18, N'marin', N'dankic', N'marindankic@gmail.com', N'GY7JXcfMvm+BlEwawjNaAGWj9/7tqrNk3ChS1QG/ZDs=', N'Mentor');

SET IDENTITY_INSERT [dbo].[Korisnik] OFF;


SET IDENTITY_INSERT [dbo].[Mentor] ON;

INSERT [dbo].[Mentor] ([Id], [Ime], [Prezime], [Email], [VrstaDjelatnostiId], [Opis]) VALUES
(11, N'Marko', N'Kovac', N'antebubalo39@gmail.com', 7,  N'Senior full-stack developer s više od 10 godina iskustva u izradi web aplikacija. Radio na projektima iz podrucja Frontend i Backend razvoja te cloud infrastrukture.'),
(12, N'Ana',   N'Peric', N'ana.peric@example.com',  8,  N'Iskusna dizajnerica specijalizirana za UX/UI i graficki dizajn. Sudjelovala u izradi vizualnog identiteta i korisnickih sucelja za brojne aplikacije.'),
(13, N'Ivan',  N'Horvat',N'ivan.horvat@example.com', 9,  N'IT savjetnik s bogatim iskustvom u cloud infrastrukturi i sistem administraciji. Vodio timove u migraciji sustava na Azure i AWS.'),
(14, N'Maja',  N'Novak', N'maja.novak@example.com', 10, N'Data scientist s iskustvom u strojnom ucenju i data engineeringu. Radio na implementaciji prediktivnih modela i obradi velikih podataka.'),
(15, N'Petra', N'Šimic', N'petra.simic@example.com',11, N'Digitalni marketing strucnjakinja specijalizirana za SEO optimizaciju i oglase na društvenim mrežama. Vodila kampanje za brendove u regiji.');

SET IDENTITY_INSERT [dbo].[Mentor] OFF;


SET IDENTITY_INSERT [dbo].[Podrucje] ON;

INSERT [dbo].[Podrucje] ([Id], [Naziv], [VrstaDjelatnostiId], [Opis]) VALUES
(8,  N'Frontend Development', 7,  N'Izrada korisnickog sucelja koristeci moderne JS biblioteke poput React, Vue.'),
(9,  N'Backend Development',  7,  N'Razvoj pozadinskih servisa i API-ja, rad s bazama podataka.'),
(10, N'UX/UI Design',         8,  N'Korisnicko iskustvo i dizajn aplikacija.'),
(11, N'Graficki dizajn',      8,  N'Graficki dizajn za web i tiskane materijale.'),
(12, N'Cloud infrastruktura', 9,  N'Rad s cloud platformama poput Azure, AWS, GCP.'),
(13, N'Sistem administracija',9,  N'Administracija sustava i mrežna sigurnost.'),
(14, N'Machine Learning',     10, N'Implementacija i treniranje modela strojnog ucenja.'),
(15, N'Data Engineering',     10, N'Obrada velikih skupova podataka i ETL procesi.'),
(16, N'SEO',                  11, N'Optimizacija web stranica za tražilice.'),
(17, N'Social Media Ads',     11, N'Oglasi na društvenim mrežama, meta targeting.');

SET IDENTITY_INSERT [dbo].[Podrucje] OFF;


INSERT [dbo].[MentorPodrucje] ([MentorId], [PodrucjeId]) VALUES
(11, 8),
(11, 9),
(11, 12),
(12, 10),
(12, 11),
(13, 12),
(13, 13),
(14, 14),
(14, 15),
(15, 16),
(15, 17);

