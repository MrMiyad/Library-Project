USE LibraryManagementDB
GO
--Loans View
CREATE VIEW Loans_View AS
SELECT        Loans.LoanID, Loans.CustomerID, Customers.FullName,BookCopies.CopyID, Books.BookID, Books.Title,ReturnDate, Users.FullName AS CreatedByUser
FROM            Loans INNER JOIN
                         Customers ON Loans.CustomerID = Customers.CustomerID INNER JOIN
                         BookCopies ON Loans.CopyID = BookCopies.CopyID INNER JOIN
                         Books ON BookCopies.BookID = Books.BookID INNER JOIN
                         Users ON Loans.UserID = Users.UserID
                         GO

--Book Copy View
CREATE View Book_Copies_View As
SELECT        BookCopies.CopyID, BookCopies.BookID, BookCopies.Barcode, Books.Title, Books.ISBN
FROM            BookCopies INNER JOIN
                         Books ON BookCopies.BookID = Books.BookID
                         GO

 --Fines View          
CREATE VIEW Fines_View AS
SELECT        Fines.FineID, Fines.LoanID,Customers.FullName As CustomerName, Fines.Amount,
CASE Fines.FineStatus
  WHEN 1 THEN 'Unpaid' WHEN 2 THEN 'Paid' WHEN 3 THEN 'Waived' ELSE 'Other' END AS Status,

 Fines.PayDate, Users.Username As PaidUser
FROM            Fines INNER JOIN
                         Loans ON Fines.LoanID = Loans.LoanID INNER JOIN
                         Customers ON Loans.CustomerID = Customers.CustomerID INNER JOIN
                         BookCopies ON Loans.CopyID = BookCopies.CopyID INNER JOIN
                         Books ON BookCopies.BookID = Books.BookID LEFT JOIN
                         Users ON Fines.PaidUserID = Users.UserID AND Loans.UserID = Users.UserID


