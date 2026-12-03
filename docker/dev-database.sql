USE [master]
GO

Create Database FirmaABC
GO

USE [FirmaABC]
GO

----------------------------------
-- Create Benutzer table ---------
----------------------------------
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Benutzer](
    [Id] [uniqueidentifier] NOT NULL,
    [Anrede] [varchar](50) NULL,
    [Vorname] [varchar](50) NULL,
    [Nachname] [varchar](50) NULL,
    [Strasse] [varchar](50) NULL,
    [PLZ] [varchar](6) NULL,
    [Stadt] [varchar](50) NULL,
    [Benutzer] [varchar](50) NULL,
    [Kennwort] [varchar](50) NULL,
    [Personalnummer] [varchar](50) NOT NULL,
    [EMail] [varchar](50) NULL,
    [Rufnummer] [varchar](50) NULL,
    [Geburtsdatum] [date] NULL,
 CONSTRAINT [PK_Benutzer] PRIMARY KEY CLUSTERED
(
    [Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

----------------------------------
-- Create Bankverbindung table ---
----------------------------------
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Bankverbindung](
    [Id] [uniqueidentifier] NOT NULL,
    [BenutzerId] [uniqueidentifier] NOT NULL,
    [IBAN] [varchar](34) NULL,
    [BIC] [varchar](11) NULL,
    [Bank] [varchar](50) NULL,
    CONSTRAINT [PK_Bankverbindung] PRIMARY KEY CLUSTERED
    (
        [Id] ASC
    ) WITH (
        PAD_INDEX = OFF,
        STATISTICS_NORECOMPUTE = OFF,
        IGNORE_DUP_KEY = OFF,
        ALLOW_ROW_LOCKS = ON,
        ALLOW_PAGE_LOCKS = ON
    ) ON [PRIMARY],
    CONSTRAINT [FK_Bankverbindung_Benutzer]
        FOREIGN KEY ([BenutzerId])
        REFERENCES [dbo].[Benutzer] ([Id])
        ON DELETE CASCADE
) ON [PRIMARY]
GO


-- Seed Benutzer Data (synthetic)
INSERT [dbo].[Benutzer] ([Anrede], [Vorname], [Nachname], [Strasse], [PLZ], [Stadt], [Benutzer], [Kennwort], [Personalnummer], [EMail], [Rufnummer], [Id], [Geburtsdatum]) VALUES (N'Frau', N'Neuer Name', N'Albrecht', N'Lindenallee 12', N'60311', N'Frankfurt am Main', N'Lena.Albrecht@example.com', N'keine', N'61203948', N'Lena.Albrecht@example.com', N'+49 69 90009060', N'bdd640fb-0667-4ad1-9c80-317fa3b1799d', CAST(N'1970-01-01' AS Date))
GO
INSERT [dbo].[Benutzer] ([Anrede], [Vorname], [Nachname], [Strasse], [PLZ], [Stadt], [Benutzer], [Kennwort], [Personalnummer], [EMail], [Rufnummer], [Id], [Geburtsdatum]) VALUES (N'Herr', N'Jonas', N'Weber', N'Mainzer Weg 31', N'60311', N'Frankfurt am Main', N'jweber@example.org', N'"Q7k)*48Tp2v81$', N'45573846', N'jweber@example.org', N'+49 69 90009059', N'23b8c1e9-3924-46de-beb1-3b9046685257', CAST(N'1972-03-14' AS Date))
GO
INSERT [dbo].[Benutzer] ([Anrede], [Vorname], [Nachname], [Strasse], [PLZ], [Stadt], [Benutzer], [Kennwort], [Personalnummer], [EMail], [Rufnummer], [Id], [Geburtsdatum]) VALUES (N'Herr', N'Ruben', N'van Brügge', N'Lindenallee 12', N'60311', N'Frankfurt am Main', N'ruben.van-bruegge-extern@example.com', N';5WxQ2e-8:m6n8(', N'88104712', N'ruben.van-bruegge-extern@example.com', N'+49 69 90009083', N'bd9c66b3-ad3c-4d6d-9a3d-1fa7bc8960a9', CAST(N'1970-01-01' AS Date))
GO
INSERT [dbo].[Benutzer] ([Anrede], [Vorname], [Nachname], [Strasse], [PLZ], [Stadt], [Benutzer], [Kennwort], [Personalnummer], [EMail], [Rufnummer], [Id], [Geburtsdatum]) VALUES (N'Herr', N'Tobias', N'Keller', N'Lindenallee 12', N'60311', N'Frankfurt am Main', N'tkeller@example.org', N'r5N+K!z88P/1tVw', N'76543210', N'tkeller@example.org', N'+49 69 90009054', N'972a8469-1641-4f82-8b9d-2434e465e150', CAST(N'1965-07-22' AS Date))
GO
INSERT [dbo].[Benutzer] ([Anrede], [Vorname], [Nachname], [Strasse], [PLZ], [Stadt], [Benutzer], [Kennwort], [Personalnummer], [EMail], [Rufnummer], [Id], [Geburtsdatum]) VALUES (NULL, N'a', N'a', N'a', NULL, N'a', NULL, NULL, N'42', NULL, NULL, N'17fc695a-07a0-4a6e-8822-e8f36c031199', NULL)
GO
INSERT [dbo].[Benutzer] ([Anrede], [Vorname], [Nachname], [Strasse], [PLZ], [Stadt], [Benutzer], [Kennwort], [Personalnummer], [EMail], [Rufnummer], [Id], [Geburtsdatum]) VALUES (N'Herr', N'Lukas', N'Hartmann', N'Mainzer Weg 31', N'60311', N'Frankfurt am Main', N'lhartmann@example.org', N'k3=S2V%\28Zod7_', N'74433261', N'lhartmann@example.org', N'+49 69 90009058', N'9a1de644-815e-46d1-bb8f-aa1837f8a88b', CAST(N'1969-11-30' AS Date))
GO
INSERT [dbo].[Benutzer] ([Anrede], [Vorname], [Nachname], [Strasse], [PLZ], [Stadt], [Benutzer], [Kennwort], [Personalnummer], [EMail], [Rufnummer], [Id], [Geburtsdatum]) VALUES (N'Herr', N'Felix', N'Schuster', N'Mainzer Weg 31', N'60311', N'Frankfurt am Main', N'fschuster@example.org', N'9gM+1X<O5qH!N=e', N'75316420', N'fschuster@example.org', N'+49 69 90009057', N'b74d0fb1-32e7-4629-8fad-c1a606cb0fb3', CAST(N'1966-05-05' AS Date))
GO
INSERT [dbo].[Benutzer] ([Anrede], [Vorname], [Nachname], [Strasse], [PLZ], [Stadt], [Benutzer], [Kennwort], [Personalnummer], [EMail], [Rufnummer], [Id], [Geburtsdatum]) VALUES (N'Herr Dr.', N'Karl Heinz', N'Brandt', N'Mainzer Weg 31', N'60311', N'Frankfurt am Main', N'Karl-Heinz.Brandt@example.com', N'sb2c)d_r?y5l#Hjl', N'22887416', N'Karl-Heinz.Brandt@example.com', N'+49 69 90009088', N'6b65a6a4-8b81-48f6-b38a-088ca65ed389', CAST(N'1970-01-01' AS Date))
GO
INSERT [dbo].[Benutzer] ([Anrede], [Vorname], [Nachname], [Strasse], [PLZ], [Stadt], [Benutzer], [Kennwort], [Personalnummer], [EMail], [Rufnummer], [Id], [Geburtsdatum]) VALUES (N'Frau', N'Anna', N'Wolf', N'Beispielstraße 1', N'10115', N'Berlin', N'anna.wolf@example.net', N'Sommer2024!', N'00471123', N'anna.wolf@example.net', N'+49 30 23125874', N'47378190-96da-4dac-b2ff-5d2a386ecbe0', CAST(N'1981-06-17' AS Date))
GO
INSERT [dbo].[Benutzer] ([Anrede], [Vorname], [Nachname], [Strasse], [PLZ], [Stadt], [Benutzer], [Kennwort], [Personalnummer], [EMail], [Rufnummer], [Id], [Geburtsdatum]) VALUES (N'Herr', N'Elias', N'Roth', N'Lindenallee 12', N'60311', N'Frankfurt am Main', N'elias.roth@example.com', N'5Q+n4!c_8:2tD?7', N'AZB 12', N'elias.roth@example.com', N'+49 69 90009089', N'c241330b-01a9-471f-9e8a-774bcf36d58b', CAST(N'2004-02-29' AS Date))
GO
INSERT [dbo].[Benutzer] ([Anrede], [Vorname], [Nachname], [Strasse], [PLZ], [Stadt], [Benutzer], [Kennwort], [Personalnummer], [EMail], [Rufnummer], [Id], [Geburtsdatum]) VALUES (N'Herr', N'Test_Vorname', N'Test_Nachname', N'Test_Strasse', N'86150', N'Augsburg', N'test@example.com', N'test1234', N'123456', N'test@example.org', N'1234567', N'6c307511-b2b9-437a-a8df-6ec4ce4a2bbd', CAST(N'1970-01-01' AS Date))
GO
INSERT [dbo].[Benutzer] ([Anrede], [Vorname], [Nachname], [Strasse], [PLZ], [Stadt], [Benutzer], [Kennwort], [Personalnummer], [EMail], [Rufnummer], [Id], [Geburtsdatum]) VALUES (N'Herr', N'Martin', N'Lang', N'Lindenallee 12', N'60311', N'Frankfurt am Main', N'mlang@example.org', N'9yS#;yC03D5&+bD', N'92837465', N'mlang@example.org', N'+49 69 90009051', N'371ecd7b-27cd-4130-8722-9389571aa876', CAST(N'1963-09-09' AS Date))
GO
INSERT [dbo].[Benutzer] ([Anrede], [Vorname], [Nachname], [Strasse], [PLZ], [Stadt], [Benutzer], [Kennwort], [Personalnummer], [EMail], [Rufnummer], [Id], [Geburtsdatum]) VALUES (N'Frau', N'Julia', N'O''Neill', N'Am Teststück 5', N'10245', N'Berlin', N'julia.oneill@example.net', N'X!t6fn/cB9:o', N'81920130', N'julia.oneill@example.net', N'+49 30 23125874', N'1a2a73ed-562b-4f79-8374-59eef50bea63', CAST(N'1986-12-31' AS Date))
GO
INSERT [dbo].[Benutzer] ([Anrede], [Vorname], [Nachname], [Strasse], [PLZ], [Stadt], [Benutzer], [Kennwort], [Personalnummer], [EMail], [Rufnummer], [Id], [Geburtsdatum]) VALUES (N'Herr', N'Leon', N'Becker', N'Mainzer Weg 31', N'60311', N'Frankfurt am Main', N'leon.becker@example.com', N'AKd%cQF#Yl8rÄG4', N'97538618', N'leon.becker@example.com', N'+49 69 90009067', N'5be6128e-18c2-4797-a142-ea7d17be3111', CAST(N'1970-01-01' AS Date))
GO
INSERT [dbo].[Benutzer] ([Anrede], [Vorname], [Nachname], [Strasse], [PLZ], [Stadt], [Benutzer], [Kennwort], [Personalnummer], [EMail], [Rufnummer], [Id], [Geburtsdatum]) VALUES (NULL, N'qwe', N'qwe', N'qwer', NULL, N'qwe', NULL, NULL, N'8', NULL, NULL, N'43b7a3a6-9a8d-4a03-980d-7b71d8f56413', NULL)
GO
INSERT [dbo].[Benutzer] ([Anrede], [Vorname], [Nachname], [Strasse], [PLZ], [Stadt], [Benutzer], [Kennwort], [Personalnummer], [EMail], [Rufnummer], [Id], [Geburtsdatum]) VALUES (N'Herr', N'Jan', N'Vogt', N'Unter den Musterlinden 2', N'10117', N'Berlin', N'jan.r.vogt@example.com', N'B+n%_u7!Lw*2;x8', N'31149965', N'jan.r.vogt@example.com', N'+49 30 23125055', N'759cde66-bacf-43d0-8b1f-9163ce9ff57f', CAST(N'1970-01-01' AS Date))
GO
INSERT [dbo].[Benutzer] ([Anrede], [Vorname], [Nachname], [Strasse], [PLZ], [Stadt], [Benutzer], [Kennwort], [Personalnummer], [EMail], [Rufnummer], [Id], [Geburtsdatum]) VALUES (N'Herr', N'Uwe', N'Seidel', N'Lindenallee 12', N'60311', N'Frankfurt am Main', N'useidel@example.org', N'*9FxZ2B/Z05d6OA', N'54326789', N'useidel@example.org', N'+49 6990009052', N'ec1b8ca1-f91e-4d4c-9ff4-9b7889463e85', CAST(N'1962-02-01' AS Date))
GO
INSERT [dbo].[Benutzer] ([Anrede], [Vorname], [Nachname], [Strasse], [PLZ], [Stadt], [Benutzer], [Kennwort], [Personalnummer], [EMail], [Rufnummer], [Id], [Geburtsdatum]) VALUES (N'Herr Dr.', N'Bernd', N'Kühn', N'Unter den Musterlinden 2', N'10117', N'Berlin', N'bernd.kuehn@example.com', N'j8%Yw(Qv&fN#c0n', N'31149076', N'bernd.kuehn@example.com', N'+49 30 23125055', N'4b0dbb41-8d52-48f1-942c-3fe860e7a113', CAST(N'1970-01-01' AS Date))
GO
INSERT [dbo].[Benutzer] ([Anrede], [Vorname], [Nachname], [Strasse], [PLZ], [Stadt], [Benutzer], [Kennwort], [Personalnummer], [EMail], [Rufnummer], [Id], [Geburtsdatum]) VALUES (N'Frau', N'Sabine', N'Möller28', N'Kastanienhof 10', N'10117', N'Berlin', N'sabine.moeller@example.net', N'Sommer2024!', N'97625431', N'sabine.moeller@example.net', N'+49 30 23125874', N'e2acf72f-9e57-4f7a-a0ee-89aed453dd32', CAST(N'1979-01-01' AS Date))
GO
INSERT [dbo].[Benutzer] ([Anrede], [Vorname], [Nachname], [Strasse], [PLZ], [Stadt], [Benutzer], [Kennwort], [Personalnummer], [EMail], [Rufnummer], [Id], [Geburtsdatum]) VALUES (N'Frau', N'Petra', N'Schulz', N'Lindenallee 12', N'60311', N'Frankfurt am Main', N'pschulz@example.org', N'?G2r3"C^NnA3Y$&', N'23456789', N'pschulz@example.org', N'+49 69 90009055', N'3139d32c-93cd-49bf-9c94-1cf0dc98d2c1', CAST(N'1959-01-01' AS Date))
GO
INSERT [dbo].[Benutzer] ([Anrede], [Vorname], [Nachname], [Strasse], [PLZ], [Stadt], [Benutzer], [Kennwort], [Personalnummer], [EMail], [Rufnummer], [Id], [Geburtsdatum]) VALUES (N'Frau', N'Maximiliane-Theresa', N'Lindenberg-Wittels', N'Elbuferweg 7', N'01067', N'Dresden', N'maximiliane-theresa.lindenberg-wittels@example.com', N'u''Pq9#Lm2!xZ', N'00000001', N'maximiliane-theresa.lindenberg-wittels@example.com', N'+49 351 4180012', N'a9488d99-0bbb-4599-91ce-5dd2b45ed1f0', CAST(N'1990-08-15' AS Date))
GO
ALTER TABLE [dbo].[Benutzer] ADD  CONSTRAINT [DF_Benutzer_Id]  DEFAULT (newid()) FOR [Id]
GO
ALTER TABLE [dbo].[Bankverbindung] ADD CONSTRAINT [DF_Bankverbindung_Id] DEFAULT NEWID() FOR [Id]
GO

-- Seed Bankverbindung data (synthetic)
INSERT [dbo].[Bankverbindung] ([BenutzerId], [IBAN], [BIC], [Bank]) VALUES (N'bdd640fb-0667-4ad1-9c80-317fa3b1799d', N'DE79100100105544332211', N'PBNKDEFFXXX', N'Postbank')
GO
INSERT [dbo].[Bankverbindung] ([BenutzerId], [IBAN], [BIC], [Bank]) VALUES (N'bdd640fb-0667-4ad1-9c80-317fa3b1799d', N'DE52100100105544332212', N'PBNKDEFFXXX', N'Postbank')
GO
INSERT [dbo].[Bankverbindung] ([BenutzerId], [IBAN], [BIC], [Bank]) VALUES (N'23b8c1e9-3924-46de-beb1-3b9046685257', N'DE90700202706655443322', N'HYVEDEMM', N'Unicredit Bank - Hypovereinsbank')
GO
INSERT [dbo].[Bankverbindung] ([BenutzerId], [IBAN], [BIC], [Bank]) VALUES (N'bd9c66b3-ad3c-4d6d-9a3d-1fa7bc8960a9', N'DE43370501981122334455', N'COLSDE33', N'SPARKASSE KÖLNBONN')
GO
INSERT [dbo].[Bankverbindung] ([BenutzerId], [IBAN], [BIC], [Bank]) VALUES (N'972a8469-1641-4f82-8b9d-2434e465e150', N'DE83500105178899001122', N'INGDDEFF', N'Ing-DiBa')
GO
INSERT [dbo].[Bankverbindung] ([BenutzerId], [IBAN], [BIC], [Bank]) VALUES (N'9a1de644-815e-46d1-bb8f-aa1837f8a88b', N'DE93370501982233445566', N'COLSDE33', N'Sparkasse Köln-Bonn')
GO
INSERT [dbo].[Bankverbindung] ([BenutzerId], [IBAN], [BIC], [Bank]) VALUES (N'b74d0fb1-32e7-4629-8fad-c1a606cb0fb3', N'DE76600501017766554433', N'SOLADEST600', N'Landesbank Baden-Württemberg')
GO
INSERT [dbo].[Bankverbindung] ([BenutzerId], [IBAN], [BIC], [Bank]) VALUES (N'6b65a6a4-8b81-48f6-b38a-088ca65ed389', N'DE34200505501234567890', N'HASPDEHH', N'HAMBURGER SPARKASSE')
GO
INSERT [dbo].[Bankverbindung] ([BenutzerId], [IBAN], [BIC], [Bank]) VALUES (N'47378190-96da-4dac-b2ff-5d2a386ecbe0', N'DE51300209000987654321', N'CMCIDEDD', N'TARGO Bank')
GO
INSERT [dbo].[Bankverbindung] ([BenutzerId], [IBAN], [BIC], [Bank]) VALUES (N'c241330b-01a9-471f-9e8a-774bcf36d58b', N'DE48100900004455667788', N'BEVODEBB', N'BERLINER VOLKSBANK')
GO
INSERT [dbo].[Bankverbindung] ([BenutzerId], [IBAN], [BIC], [Bank]) VALUES (N'c241330b-01a9-471f-9e8a-774bcf36d58b', N'DE21100900004455667789', N'BEVODEBB', N'BERLINER VOLKSBANK')
GO
INSERT [dbo].[Bankverbindung] ([BenutzerId], [IBAN], [BIC], [Bank]) VALUES (N'6c307511-b2b9-437a-a8df-6ec4ce4a2bbd', N'DE987654321', N'XYZ12345', N'BANK Zest')
GO
INSERT [dbo].[Bankverbindung] ([BenutzerId], [IBAN], [BIC], [Bank]) VALUES (N'371ecd7b-27cd-4130-8722-9389571aa876', N'DE34200505501234567890', N'HASPDEHH', N'Hamburger Sparkasse')
GO
INSERT [dbo].[Bankverbindung] ([BenutzerId], [IBAN], [BIC], [Bank]) VALUES (N'1a2a73ed-562b-4f79-8374-59eef50bea63', N'DE91300606013344556677', N'DAAEDEDD', N'APO Bank')
GO
INSERT [dbo].[Bankverbindung] ([BenutzerId], [IBAN], [BIC], [Bank]) VALUES (N'5be6128e-18c2-4797-a142-ea7d17be3111', N'DE76600501017766554433', N'SOLADEST600', N'LANDESBANK BADEN-WÜRTTEMBERG')
GO
INSERT [dbo].[Bankverbindung] ([BenutzerId], [IBAN], [BIC], [Bank]) VALUES (N'759cde66-bacf-43d0-8b1f-9163ce9ff57f', N'DE251005000099887766557', N'BELADEBE', N'LANDESBANK BERLIN')
GO
INSERT [dbo].[Bankverbindung] ([BenutzerId], [IBAN], [BIC], [Bank]) VALUES (N'ec1b8ca1-f91e-4d4c-9ff4-9b7889463e85', N'DE51300209000987654321', N'CMCIDEDD', N'TARGO Bank')
GO
INSERT [dbo].[Bankverbindung] ([BenutzerId], [IBAN], [BIC], [Bank]) VALUES (N'4b0dbb41-8d52-48f1-942c-3fe860e7a113', N'DE51300209000987654321', N'CMCIDEDD', N'TARGOBANK')
GO
INSERT [dbo].[Bankverbindung] ([BenutzerId], [IBAN], [BIC], [Bank]) VALUES (N'e2acf72f-9e57-4f7a-a0ee-89aed453dd32', N'DE56120300001029384756', N'BYLADEM1001', N'Deutsche Kreditbank Berlin')
GO
INSERT [dbo].[Bankverbindung] ([BenutzerId], [IBAN], [BIC], [Bank]) VALUES (N'3139d32c-93cd-49bf-9c94-1cf0dc98d2c1', N'DE56120300001029384756', N'BYLADEM1001', N'Deutsche Kreditbank Berlin')
GO
INSERT [dbo].[Bankverbindung] ([BenutzerId], [IBAN], [BIC], [Bank]) VALUES (N'a9488d99-0bbb-4599-91ce-5dd2b45ed1f0', N'DE58850503000221133355', N'OSDDDE81XXX', N'Ostsächsische Sparkasse Dresden')
GO
