using Domain.Entities;
using Infrastructure.GenericRepositoryPattern;

namespace Infrastructure.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        IGenericRepositoryAsync<User> UserRepository { get; }
        //IGenericRepositoryAsync<Trip> TripRepository { get; }
        //IGenericRepositoryAsync<TripRequest> TripRequestRepository { get; }
        //IGenericRepositoryAsync<Vehicle> VehicleRepository { get; }
        //IGenericRepositoryAsync<RiderTrip> RiderTripRepository { get; }
        //IGenericRepositoryAsync<Review> ReviewRepository { get; }
        //IGenericRepositoryAsync<Payment> PaymentRepository { get; }

        Task<int> SaveAsync();
    }

}
