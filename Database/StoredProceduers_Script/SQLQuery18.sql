create procedure SP_CreateCustomer

	@FullName nvarchar(100),
	@Phone nvarchar(20),
	@Email nvarchar(155),
	@RegistrationDate Date,
	@IsActive bit,
	@CustomerID int output
as
begin
	insert into Customers (FullName, Phone, Email, RegistrationDate, IsActive) 
              values (@FullName, @Phone, @Email, @RegistrationDate, @IsActive)
    set @CustomerID = scope_Identity()
end
go

create procedure SP_GetAllCustomers
as
begin
select CustomerID, FullName, Phone, Email, RegistrationDate,
	case 
	when IsActive = 1 then 'Active'
	when IsActive = 0 then  'InActive'  
	else 'unKnown'		
	end as Status
	from Customers 
ORDER BY IsActive DESC;
end;

go
create procedure SP_UpdateCustomer
@CustomerID int ,
@FullName nvarchar(255),
@Phone nvarchar(15),
@Email nvarchar(255),
@IsActive bit
as
begin 
update Customers
set FullName =@FullName, Phone=@Phone, Email=@Email,
IsActive=@IsActive where CustomerID=@CustomerID
end;

go

create procedure DeleteCustomer
@CustomerID int
as
begin
delete Customers where CustomerID = @CustomerID
end

go 

create trigger trg_InsteadOfDeleteCustomer on Customers
instead of delete 
as 
begin 
update Customers
	set IsActive = 0
from Customers c inner join deleted d  on c.CustomerID = d.CustomerID
end;
go

create procedure SP_GetCustomerInfoByID
@CustomerID int
as 
begin 
	select * from Customers where CustomerID = @CustomerID
end;

go

