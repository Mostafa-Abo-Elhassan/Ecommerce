using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.GenericRepositoryPattern;

namespace Infrastructure.UnitOfWork
{
    public class UnitofWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        public IGenericRepositoryAsync<User> UserRepository { get; }
        //public IGenericRepositoryAsync<Trip> TripRepository { get; }
        //public IGenericRepositoryAsync<TripRequest> TripRequestRepository { get; }
        //public IGenericRepositoryAsync<Vehicle> VehicleRepository { get; }
        //public IGenericRepositoryAsync<RiderTrip> RiderTripRepository { get; }
        //public IGenericRepositoryAsync<Review> ReviewRepository { get; }
        //public IGenericRepositoryAsync<Payment> PaymentRepository { get; }


        public UnitofWork(ApplicationDbContext context)
        {
            _context = context;
            UserRepository = new GenericRepositoryAsync<User>(_context);
            //TripRepository = new GenericRepositoryAsync<Trip>(_context);
            //TripRequestRepository = new GenericRepositoryAsync<TripRequest>(_context);
            //VehicleRepository = new GenericRepositoryAsync<Vehicle>(_context);
            //RiderTripRepository = new GenericRepositoryAsync<RiderTrip>(_context);
            //ReviewRepository = new GenericRepositoryAsync<Review>(_context);
            //PaymentRepository = new GenericRepositoryAsync<Payment>(_context);

        }

        public async Task<int> SaveAsync() => await _context.SaveChangesAsync();

        public void Dispose() => _context.Dispose();
    }

}
