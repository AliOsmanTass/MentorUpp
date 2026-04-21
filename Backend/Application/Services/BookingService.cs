using AutoMapper;
using Domain.DTOs;
using Domain.Entities;
using Domain.Enums;
using Domain.Repositories;
using Domain.Services;

namespace Application.Services;

public class BookingService : IBookingService
{
    private readonly IBookingRepository _bookingRepository;
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly ISlotRepository _slotRepository;
    private readonly IMentorRepository _mentorRepository;
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;

    public BookingService(
        IBookingRepository bookingRepository,
        IAppointmentRepository appointmentRepository,
        ISlotRepository slotRepository,
        IMentorRepository mentorRepository,
        IUserRepository userRepository,
        IMapper mapper)
    {
        _bookingRepository = bookingRepository;
        _appointmentRepository = appointmentRepository;
        _slotRepository = slotRepository;
        _mentorRepository = mentorRepository;
        _userRepository = userRepository;
        _mapper = mapper;
    }

    public async Task<BookingResponseDto> CreateBookingAsync(BookingDto dto)
    {
        ValidateBookingRequest(dto);

        var mentor = await _mentorRepository.GetByIdAsync(dto.MentorId);
        if (mentor == null || !mentor.Approved)
            throw new Exception("Mentor bulunamadi.");

        var mentee = await _userRepository.GetByIdAsync(dto.MenteeId);
        if (mentee == null)
            throw new Exception("Mentee bulunamadi.");

        if (mentor.UserId == mentee.Id)
            throw new Exception("Kendinize rezervasyon talebi olusturamazsiniz.");

        var slot = await _slotRepository.GetAvailableSlotForMentorAsync(
            dto.MentorId,
            dto.StartTime,
            dto.EndTime);
        if (slot == null)
            throw new Exception("Mentor bu zaman araliginda uygun degil.");

        var hasAppointmentOverlap = await _appointmentRepository.HasOverlapAsync(
            dto.MentorId,
            dto.MenteeId,
            dto.StartTime,
            dto.EndTime);
        if (hasAppointmentOverlap)
            throw new Exception("Secilen saat araliginda baska bir randevu var.");

        var hasOverlap = await _bookingRepository.HasOverlapAsync(
            dto.MentorId,
            dto.MenteeId,
            dto.StartTime,
            dto.EndTime);
        if (hasOverlap)
            throw new Exception("Secilen saat araliginda uygunluk yok.");

        var booking = new Booking
        {
            Id = Guid.NewGuid(),
            MentorId = dto.MentorId,
            MenteeId = dto.MenteeId,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime,
            Note = dto.Note,
            Status = BookingStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        await _bookingRepository.AddAsync(booking);

        slot.Status = SlotStatus.Blocked;
        await _slotRepository.UpdateAsync(slot);

        var createdBooking = await _bookingRepository.GetByIdAsync(booking.Id);
        return _mapper.Map<BookingResponseDto>(createdBooking);
    }

    public async Task<BookingResponseDto?> GetBookingByIdAsync(Guid id)
    {
        var booking = await _bookingRepository.GetByIdAsync(id);
        return booking == null ? null : _mapper.Map<BookingResponseDto>(booking);
    }

    public async Task<IEnumerable<BookingResponseDto>> GetBookingsByUserAsync(Guid userId)
    {
        if (userId == Guid.Empty)
            throw new Exception("Kullanici kimligi zorunludur.");

        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
            throw new Exception("Kullanici bulunamadi.");

        IEnumerable<Booking> bookings;

        if (user.Role == UserRole.Mentor)
        {
            var mentor = await _mentorRepository.GetByUserIdAsync(userId);
            if (mentor == null)
                throw new Exception("Mentor kaydi bulunamadi.");

            bookings = await _bookingRepository.GetByMentorIdAsync(mentor.Id);
        }
        else
        {
            bookings = await _bookingRepository.GetByMenteeIdAsync(userId);
        }

        return _mapper.Map<IEnumerable<BookingResponseDto>>(bookings);
    }

    public async Task<BookingResponseDto> ApproveBookingAsync(Guid bookingId, Guid mentorUserId)
    {
        if (bookingId == Guid.Empty)
            throw new Exception("Rezervasyon kimligi zorunludur.");

        if (mentorUserId == Guid.Empty)
            throw new Exception("Mentor kullanici kimligi zorunludur.");

        var mentor = await _mentorRepository.GetByUserIdAsync(mentorUserId);
        if (mentor == null || !mentor.Approved)
            throw new Exception("Mentor kaydi bulunamadi.");

        var booking = await _bookingRepository.GetByIdAsync(bookingId);
        if (booking == null)
            throw new Exception("Rezervasyon bulunamadi.");

        if (booking.MentorId != mentor.Id)
            throw new Exception("Bu rezervasyon size ait degil.");

        if (booking.Status != BookingStatus.Pending)
            throw new Exception("Rezervasyon zaten sonuclandi.");

        var hasApprovedOverlap = await _bookingRepository.HasApprovedOverlapAsync(
            booking.MentorId,
            booking.MenteeId,
            booking.StartTime,
            booking.EndTime,
            booking.Id);
        if (hasApprovedOverlap)
            throw new Exception("Bu zaman araliginda onayli rezervasyon bulunuyor.");

        var hasAppointmentOverlap = await _appointmentRepository.HasOverlapAsync(
            booking.MentorId,
            booking.MenteeId,
            booking.StartTime,
            booking.EndTime);
        if (hasAppointmentOverlap)
            throw new Exception("Bu zaman araliginda baska bir randevu var.");

        var slot = await _slotRepository.GetByMentorAndTimeAsync(
            booking.MentorId,
            booking.StartTime,
            booking.EndTime);
        if (slot == null)
            throw new Exception("Slot bulunamadi.");

        booking.Status = BookingStatus.Approved;
        await _bookingRepository.UpdateAsync(booking);

        slot.Status = SlotStatus.Booked;
        await _slotRepository.UpdateAsync(slot);

        return _mapper.Map<BookingResponseDto>(booking);
    }

    public async Task<BookingResponseDto> RejectBookingAsync(Guid bookingId, Guid mentorUserId)
    {
        if (bookingId == Guid.Empty)
            throw new Exception("Rezervasyon kimligi zorunludur.");

        if (mentorUserId == Guid.Empty)
            throw new Exception("Mentor kullanici kimligi zorunludur.");

        var mentor = await _mentorRepository.GetByUserIdAsync(mentorUserId);
        if (mentor == null || !mentor.Approved)
            throw new Exception("Mentor kaydi bulunamadi.");

        var booking = await _bookingRepository.GetByIdAsync(bookingId);
        if (booking == null)
            throw new Exception("Rezervasyon bulunamadi.");

        if (booking.MentorId != mentor.Id)
            throw new Exception("Bu rezervasyon size ait degil.");

        if (booking.Status != BookingStatus.Pending)
            throw new Exception("Rezervasyon zaten sonuclandi.");

        booking.Status = BookingStatus.Rejected;
        await _bookingRepository.UpdateAsync(booking);

        var slot = await _slotRepository.GetByMentorAndTimeAsync(
            booking.MentorId,
            booking.StartTime,
            booking.EndTime);
        if (slot != null && slot.Status == SlotStatus.Blocked)
        {
            slot.Status = SlotStatus.Available;
            await _slotRepository.UpdateAsync(slot);
        }

        return _mapper.Map<BookingResponseDto>(booking);
    }

    private static void ValidateBookingRequest(BookingDto dto)
    {
        if (dto.MentorId == Guid.Empty)
            throw new Exception("Mentor kimligi zorunludur.");

        if (dto.MenteeId == Guid.Empty)
            throw new Exception("Mentee kimligi zorunludur.");

        if (dto.StartTime == default || dto.EndTime == default)
            throw new Exception("Baslangic ve bitis zamani zorunludur.");

        if (dto.StartTime >= dto.EndTime)
            throw new Exception("Baslangic zamani bitis zamanindan once olmalidir.");

        if (dto.StartTime <= DateTime.UtcNow)
            throw new Exception("Baslangic zamani gelecekte olmalidir.");

        if (dto.Note != null && dto.Note.Length > 500)
            throw new Exception("Not en fazla 500 karakter olabilir.");
    }
}
