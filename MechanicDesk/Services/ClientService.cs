using MechanicDesk.DataBase;
using MechanicDesk.DTOs.CarDTO;
using MechanicDesk.DTOs.ClientDTO;
using MechanicDesk.ExceptionHandling;
using MechanicDesk.Mappers.CarMappers;
using MechanicDesk.Mappers.ClientMappers;
using MechanicDesk.Models;
using MechanicDesk.Services.Interfaces;
using MechanicDesk.UnitOfWork;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace MechanicDesk.Services;

public class ClientService : IClientServices
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly AppDbContext _appDbContext;

    public ClientService(IUnitOfWork unitOfWork, AppDbContext appDbContext)
    {
        _unitOfWork = unitOfWork;
        _appDbContext = appDbContext;
    }

    public IEnumerable<GetClientDTO> GetAll()
    {

        return _unitOfWork.Clients.GetAllClientsFullInfos().ToGetClientDTOList();
        
    }
    public IEnumerable<GetCarDTO> GetMyCar(int clientId)
    {
        var cars = _unitOfWork.Cars.GetCarByClientId(clientId);
        return cars.ToCarDTOList();
    }
    public GetClientDTO GetById(int id)
    {
        var getId = _unitOfWork.Clients.GetClientFullInformationById(id);

        if (getId is null) 
        { 
            throw new KeyNotFoundException($"Client by id: {id} is not found");
        }

        return getId.ToGetClientDTO(); 
    }
    public GetClientDTO Create(CreateClientDTO createClientDTO)
    {
        var client = createClientDTO.ToClient();

        
            var userName = createClientDTO.UserName.ToLower();

            if (_appDbContext.Users.Any(u => u.UserName == userName))
                throw new UsernameTakenException();

            var user = new User { UserName = userName, Role = Roles.Client };

            user.PasswordHash = new PasswordHasher<User>().HashPassword(user, createClientDTO.Password);

            client.User = user;
        

        _unitOfWork.Clients.Create(client);
        _unitOfWork.Commit();

        return client.ToGetClientDTO();
        
    }
    public GetClientDTO Update(int id, UpdateClientDTO updateClientDTO)
    {
        var getClient = _unitOfWork.Clients.GetById(c => c.Id == id);
        if (getClient is null) throw new KeyNotFoundException($"Client by id: {id} is not found");

        updateClientDTO.ToUpdateClient(getClient);

        _unitOfWork.Clients.Update(getClient);
        _unitOfWork.Commit();

        return _unitOfWork.Clients.GetClientFullInformationById(id)!.ToGetClientDTO();
    }
    public Client Delete(int id)
    {
        var getId = _unitOfWork.Clients.GetById(c => c.Id == id);

        if(getId is null)
        {
            throw new KeyNotFoundException($"Client by id: {id} is not found");
        }

        var deleted = _unitOfWork.Clients.Delete(getId);
        _unitOfWork.Commit();
        return deleted;
    }   

    
}
