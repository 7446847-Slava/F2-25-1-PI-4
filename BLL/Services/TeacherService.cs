using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using BLL.DTOs;
using BLL.Exceptions;
using BLL.Interfaces;
using DAL.Entities;
using DAL.Interfaces;

namespace BLL.Services
{
    public class TeacherService : ITeacherService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public TeacherService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TeacherDTO>> GetAllTeachersAsync()
        {
            var teachers = await _unitOfWork.TeacherRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<TeacherDTO>>(teachers);
        }

        public async Task AddTeacherAsync(TeacherDTO teacherDto)
        {
            if (string.IsNullOrWhiteSpace(teacherDto.LastName) || string.IsNullOrWhiteSpace(teacherDto.FirstName))
                throw new ValidationException("Ім'я та прізвище викладача є обов'язковими.");

            var teacher = _mapper.Map<Teacher>(teacherDto);
            await _unitOfWork.TeacherRepository.AddAsync(teacher);
            await _unitOfWork.SaveAsync();
        }

        public async Task DeleteTeacherAsync(int id)
        {
            var teacher = await _unitOfWork.TeacherRepository.GetByIdAsync(id);
            if (teacher == null)
            {
                throw new KeyNotFoundException("Викладача не знайдено в базі даних.");
            }
            _unitOfWork.TeacherRepository.Delete(teacher);
            await _unitOfWork.SaveAsync();
        }
    }
}