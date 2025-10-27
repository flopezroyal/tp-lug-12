-- Script de creación de base de datos UAIStore
-- SQL Server

USE master;
GO

-- Crear base de datos si no existe
IF NOT EXISTS(SELECT * FROM sys.databases WHERE name = 'UAIStore')
BEGIN
    CREATE DATABASE UAIStore;
END
GO

USE UAIStore;
GO

-- Crear tabla Categoria
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Categoria' AND xtype='U')
BEGIN
    CREATE TABLE Categoria (
        Id int IDENTITY(1,1) NOT NULL,
        Descripcion nvarchar(100) NOT NULL,
        CONSTRAINT PK_Categoria PRIMARY KEY (Id)
    );
END
GO

-- Crear tabla Aplicacion
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Aplicacion' AND xtype='U')
BEGIN
    CREATE TABLE Aplicacion (
        Id int IDENTITY(1,1) NOT NULL,
        Titulo nvarchar(100) NOT NULL,
        Descripcion nvarchar(500) NOT NULL,
        Desarrolladora nvarchar(100) NOT NULL,
        Precio decimal(18,2) NOT NULL,
        IdCategoria int NOT NULL,
        CONSTRAINT PK_Aplicacion PRIMARY KEY (Id),
        CONSTRAINT FK_Aplicacion_Categoria FOREIGN KEY (IdCategoria) REFERENCES Categoria(Id),
        CONSTRAINT CK_Aplicacion_Precio CHECK (Precio >= 0)
    );
END
GO

-- Insertar categorías iniciales
IF NOT EXISTS (SELECT * FROM Categoria)
BEGIN
    INSERT INTO Categoria (Descripcion) VALUES 
    ('Juegos'),
    ('Productividad'),
    ('Educación'),
    ('Entretenimiento'),
    ('Comunicación');
END
GO

-- Insertar algunas aplicaciones de ejemplo
IF NOT EXISTS (SELECT * FROM Aplicacion)
BEGIN
    INSERT INTO Aplicacion (Titulo, Descripcion, Desarrolladora, Precio, IdCategoria) VALUES 
    ('Super Adventure Game', 'Un emocionante juego de aventuras con gráficos increíbles', 'GameStudio Inc', 29.99, 1),
    ('Office Suite Pro', 'Suite completa de herramientas de oficina para mejorar tu productividad', 'ProductiveSoft', 49.99, 2),
    ('Learn Math Fast', 'Aplicación educativa para aprender matemáticas de forma divertida', 'EduTech Solutions', 19.99, 3),
    ('Music Player Plus', 'Reproductor de música con funciones avanzadas y ecualizador', 'MediaCorp', 9.99, 4),
    ('Chat Connect', 'Aplicación de mensajería instantánea con videollamadas', 'ConnectApps', 0.00, 5);
END
GO

PRINT 'Base de datos UAIStore creada exitosamente con datos iniciales';