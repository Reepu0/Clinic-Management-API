using AutoMapper;
using ClinicManagement.DTOs.Doctors;
using ClinicManagement.Entities;
using ClinicManagement.Exceptions;
using ClinicManagement.Repositories.Interfaces;
using ClinicManagement.Services.Interfaces;

namespace ClinicManagement.Services.Classes
{
    public class DoctorService : IDoctorService
    {
        private readonly IDoctorRepository _doctorRepository;
        private readonly IMapper _mapper;

        public DoctorService(IDoctorRepository doctorRepository, IMapper mapper)
        {
            _doctorRepository = doctorRepository;
            _mapper = mapper;
        }
        public async Task<DoctorDto> CreateAsync(CreateDoctorDto dto, CancellationToken ct = default)
        {
            if (await _doctorRepository.AnyAsync(d => d.Phone == dto.Phone, ct))
                throw new ConflictException($"This Phone {dto.Phone} already exists.");

            if (await _doctorRepository.AnyAsync(d => d.Email == dto.Email, ct))
                throw new ConflictException($"This Email {dto.Email} already exists.");


            var doctor = _mapper.Map<Doctor>(dto);

            await _doctorRepository.AddAsync(doctor,ct);

            return _mapper.Map<DoctorDto>(doctor);

        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetById(id, ct);

            if (doctor is null) return false;
            
            await _doctorRepository.DeleteAsync(doctor, ct);
            
            return true;
        }

        public async Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct = default)
        {
            var doctors = await _doctorRepository.GetAllWithClinicAsync(ct);
            return _mapper.Map<IEnumerable<DoctorDto>>(doctors);
        }

        public async Task<DoctorDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {

            var doctor = await _doctorRepository.GetByIdWithClinicAsync(id , ct);

            if (doctor == null) return null;

            return _mapper.Map<DoctorDto>(doctor);
        }

        public async Task<bool> UpdateAsync(int id, UpdateDoctorDto dto, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetById(id, ct);

            if (doctor is null) return false;

            if (await _doctorRepository.AnyAsync(d => d.Phone == dto.Phone && d.Id != id, ct))
                throw new ConflictException($"This Phone {dto.Phone} already exists");

            if (await _doctorRepository.AnyAsync(d => d.Email == dto.Email && d.Id != id, ct))
                throw new ConflictException($"This Email {dto.Email} already exists");

            _mapper.Map(dto, doctor);

            await _doctorRepository.UpdateAsync(doctor, ct);

            return true;
        }
    }
}
