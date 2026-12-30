using AutoMapper;
using ClinicManagement.DTOs.Appointments;
using ClinicManagement.DTOs.Clinics;
using ClinicManagement.DTOs.Doctors;
using ClinicManagement.DTOs.Patients;
using ClinicManagement.Entities;

namespace ClinicManagement.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapClinic();
            MapPatient();
            MapDoctor();
            MapAppointment();
        }

        private void MapClinic()
        {
            CreateMap<Clinic, ClinicDto>();
            CreateMap<CreateClinicDto, Clinic>();
            CreateMap<UpdateClinicDto, Clinic>();
        }
        private void MapPatient()
        {
            CreateMap<Patient, PatientDto>();
            CreateMap<CreatePatientDto, Patient>();
            CreateMap<UpdatePatientDto, Patient>();
        }
        private void MapDoctor()
        {
            CreateMap<Doctor, DoctorDto>();
            CreateMap<CreateDoctorDto, Doctor>();
            CreateMap<UpdateDoctorDto, Doctor>();
        }

        private void MapAppointment()
        {
            CreateMap<Appointment, AppointmentDto>()
                .ForMember(dest => dest.ClinicName, opt => opt.MapFrom(src => src.Doctor.Clinic.Name))
                .ForMember(dest => dest.PatientName, opt => opt.MapFrom(src => src.Patient.FullName))
                .ForMember(dest => dest.DoctorName, opt => opt.MapFrom(src => src.Doctor.FullName));
            CreateMap<CreateAppointmentDto, Appointment>()
                .ForMember(dest => dest.EndTime, opt => opt.MapFrom(src => src.StartTime.AddMinutes(src.DurationMinutes)));

        }
    }
}
