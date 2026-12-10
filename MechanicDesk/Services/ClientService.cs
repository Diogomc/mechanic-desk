using MechanicDesk.DataBase;
using MechanicDesk.DTOs.ClientDTO;
using MechanicDesk.Mappers.ClientMappers;
using MechanicDesk.Models;
using MechanicDesk.Services.Interfaces;
using MechanicDesk.UnitOfWork;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace MechanicDesk.Services;

public class ClientService : IClientServices
{
    private readonly IUnitOfWork _unitOfWork;

    public ClientService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public IEnumerable<GetClientDTO> GetAll()
    {

        return _unitOfWork.Clients.GetAllClientsFullInfos().ToGetClientDTOList();
        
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
        var created = createClientDTO.ToClient();

        _unitOfWork.Clients.Create(created);
        _unitOfWork.Commit();

        return created.ToGetClientDTO();
        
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
