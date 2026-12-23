using MechanicDesk.DTOs.CarDTO;
using MechanicDesk.Mappers.CarMappers;
using MechanicDesk.Models;
using MechanicDesk.Services.Interfaces;
using MechanicDesk.UnitOfWork;

namespace MechanicDesk.Services;

public class CarServices : ICarServices
{
    private readonly IUnitOfWork _unitOfWork;
    public CarServices(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    public IEnumerable<GetCarDTO> GetAllCars()
    {
        return _unitOfWork.Cars.GetAll().ToCarDTOList();
    }
    public GetCarDTO GetCarByID(int id)
    {
        var carId = _unitOfWork.Cars.GetCarFullInformationById(id);

        if (carId is null) throw new KeyNotFoundException($"Car by Id: {id} is not found");

        return carId.ToCarDTO();
    }
    public IEnumerable<GetCarDTO> GetMyCar(int clientId)
    {
        var cars = _unitOfWork.Cars.GetCarByClientId(clientId);
        return cars.ToCarDTOList();
    }
    public GetCarDTO CreateCar(CreateCarDTO createCarDTO)
    {
        var created = createCarDTO.ToCreateCar();

        var client = _unitOfWork.Clients.GetById(c => c.Id == createCarDTO.ClientId);
        if (client is null) throw new KeyNotFoundException($"the client ID {createCarDTO.ClientId} is not found");

        _unitOfWork.Cars.Create(created);
        _unitOfWork.Commit();

        return created.ToCarDTO();
    }
    public GetCarDTO UpdateCar(int id, UpdateCarDTO updateCarDTO)
    {
        var getCar = _unitOfWork.Cars.GetById(c => c.Id == id);
        if(getCar is null) throw new KeyNotFoundException($"Car by Id: {id} is not found");

        var client = _unitOfWork.Clients.GetById(c => c.Id == updateCarDTO.ClientId);
        if(client is null) throw new KeyNotFoundException($"Client by Id: {updateCarDTO.ClientId} is not found");

        updateCarDTO.ToUpdateCar(getCar);
        _unitOfWork.Commit();

        return _unitOfWork.Cars.GetCarFullInformationById(id)!.ToCarDTO();
    }
    public Car Delete(int id)
    {
        var carId = _unitOfWork.Cars.GetById(c => c.Id == id);
        if (carId is null) throw new KeyNotFoundException($"Car by Id: {id} is not found");
        var deleted = _unitOfWork.Cars.Delete(carId);
        _unitOfWork.Commit();

        return deleted;
    } 
}
