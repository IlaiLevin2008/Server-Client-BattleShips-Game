CREATE TABLE [dbo].[Users] (
    [Username] NVARCHAR (50) NOT NULL,
    [Password] NVARCHAR (50) NOT NULL,
    [Loses]    INT           NULL,
    [Wins]     INT           NULL,
    PRIMARY KEY CLUSTERED ([Username] ASC)
);

