using AutoMapper;
using LifeWithSport.Api.DTOs;
using LifeWithSport.Api.MappingProfiles;
using LifeWithSport.Core.Models;
using Xunit;

namespace LifeWithSport.Tests.MappingTests
{
    public class MappingProfileTests
    {
        private readonly IMapper _mapper;

        public MappingProfileTests()
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<MappingProfile>();
            });
            _mapper = config.CreateMapper();
        }

        #region Club Mappings

        [Fact]
        public void Map_Club_To_ClubDto_ShouldMapAllProperties()
        {
            // Arrange
            var club = new Club
            {
                Id = 1,
                Name = "Football Club",
                Address = "123 Main St",
                ContactEmail = "contact@fc.com",
                PhoneNumber = "123-456-7890",
                Sports = new List<Sport>
                {
                    new Sport { Id = 1, Name = "Football" },
                    new Sport { Id = 2, Name = "Basketball" }
                }
            };

            // Act
            var result = _mapper.Map<ClubDto>(club);

            // Assert
            Assert.Equal(club.Id, result.Id);
            Assert.Equal(club.Name, result.Name);
            Assert.Equal(club.Address, result.Address);
            Assert.Equal(club.ContactEmail, result.ContactEmail);
            Assert.Equal(club.PhoneNumber, result.PhoneNumber);
            Assert.Equal(club.Sports.Count, result.SportsCount);
        }

        [Fact]
        public void Map_Club_To_ClubDto_WithEmptySports_ShouldMapSportsCountToZero()
        {
            // Arrange
            var club = new Club
            {
                Id = 1,
                Name = "Football Club",
                Sports = new List<Sport>()
            };

            // Act
            var result = _mapper.Map<ClubDto>(club);

            // Assert
            Assert.Equal(0, result.SportsCount);
        }

        #endregion

        #region Person Mappings

        [Fact]
        public void Map_Person_To_PersonDto_ShouldMapAllProperties()
        {
            // Arrange
            var person = new Person
            {
                Id = 1,
                FirstName = "John",
                LastName = "Doe",
                BirthYear = 1990,
                Address = "123 Main St",
                Allergies = "Peanuts",
                Email = "john.doe@example.com",
                Phone = "123-456-7890",
                Role = PersonRole.Player
            };

            // Act
            var result = _mapper.Map<PersonDto>(person);

            // Assert
            Assert.Equal(person.Id, result.Id);
            Assert.Equal(person.FirstName, result.FirstName);
            Assert.Equal(person.LastName, result.LastName);
            Assert.Equal(person.BirthYear, result.BirthYear);
            Assert.Equal(person.Address, result.Address);
            Assert.Equal(person.Allergies, result.Allergies);
            Assert.Equal(person.Email, result.Email);
            Assert.Equal(person.Phone, result.Phone);
            Assert.Equal(person.Role, result.Role);
            Assert.Equal($"{person.FirstName} {person.LastName}", result.FullName);
        }

        [Fact]
        public void Map_CreatePersonDto_To_Person_ShouldMapAllProperties()
        {
            // Arrange
            var createDto = new CreatePersonDto
            {
                FirstName = "Jane",
                LastName = "Smith",
                BirthYear = 1985,
                Address = "456 Oak St",
                Allergies = "None",
                Email = "jane.smith@example.com",
                Phone = "987-654-3210",
                Role = PersonRole.Coach
            };

            // Act
            var result = _mapper.Map<Person>(createDto);

            // Assert
            Assert.Equal(createDto.FirstName, result.FirstName);
            Assert.Equal(createDto.LastName, result.LastName);
            Assert.Equal(createDto.BirthYear, result.BirthYear);
            Assert.Equal(createDto.Address, result.Address);
            Assert.Equal(createDto.Allergies, result.Allergies);
            Assert.Equal(createDto.Email, result.Email);
            Assert.Equal(createDto.Phone, result.Phone);
            Assert.Equal(createDto.Role, result.Role);
        }

        [Fact]
        public void Map_UpdatePersonContactDto_To_Person_ShouldMapOnlyNonNullProperties()
        {
            // Arrange
            var existingPerson = new Person
            {
                Id = 1,
                FirstName = "John",
                LastName = "Doe",
                Address = "Old Address",
                Email = "old@example.com",
                Phone = "old-phone"
            };

            var updateDto = new UpdatePersonContactDto
            {
                Address = "New Address",
                Phone = "new-phone"
                // Email is null, should not update
            };

            // Act
            var result = _mapper.Map(updateDto, existingPerson);

            // Assert
            Assert.Equal("New Address", result.Address);
            Assert.Equal("new-phone", result.Phone);
            Assert.Equal("old@example.com", result.Email); // Should remain unchanged
        }

        #endregion

        #region Team Mappings

        [Fact]
        public void Map_Team_To_TeamDto_ShouldMapAllProperties()
        {
            // Arrange
            var sport = new Sport { Id = 1, Name = "Football" };
            var ageGroup = new AgeGroup { Id = 1, Name = "U-18", Sport = sport };
            var team = new Team
            {
                Id = 1,
                Name = "Youth Team",
                Type = "A-Lag",
                AgeGroupId = 1,
                AgeGroup = ageGroup,
                PersonTeams = new List<PersonTeam>
                {
                    new PersonTeam { PersonId = 1, TeamId = 1 },
                    new PersonTeam { PersonId = 2, TeamId = 1 },
                    new PersonTeam { PersonId = 3, TeamId = 1 }
                }
            };

            // Act
            var result = _mapper.Map<TeamDto>(team);

            // Assert
            Assert.Equal(team.Id, result.Id);
            Assert.Equal(team.Name, result.Name);
            Assert.Equal(team.Type, result.Type);
            Assert.Equal(team.AgeGroupId, result.AgeGroupId);
            Assert.Equal(team.AgeGroup.Name, result.AgeGroupName);
            Assert.Equal(team.AgeGroup.Sport.Name, result.SportName);
            Assert.Equal(team.PersonTeams.Count, result.MemberCount);
        }

        [Fact]
        public void Map_Team_To_TeamDto_WithNullAgeGroup_ShouldHandleNullReferences()
        {
            // Arrange
            var team = new Team
            {
                Id = 1,
                Name = "Youth Team",
                AgeGroupId = 1,
                AgeGroup = null!, // This would cause issues in real scenarios
                PersonTeams = new List<PersonTeam>()
            };

            // Act & Assert - AutoMapper handles null navigation gracefully by setting null to destination properties
            var result = _mapper.Map<TeamDto>(team);
            Assert.Null(result.AgeGroupName);
            Assert.Null(result.SportName);
        }

        #endregion

        #region Booking Mappings

        [Fact]
        public void Map_Booking_To_BookingDto_ShouldMapAllProperties()
        {
            // Arrange
            var facility = new Facility { Id = 1, Name = "Main Field" };
            var team = new Team { Id = 1, Name = "First Team" };
            var createdBy = new Person { Id = 1, FirstName = "John", LastName = "Coach" };

            var booking = new Booking
            {
                Id = 1,
                FacilityId = 1,
                TeamId = 1,
                StartTime = new DateTime(2025, 1, 1, 10, 0, 0),
                EndTime = new DateTime(2025, 1, 1, 12, 0, 0),
                CreatedById = 1,
                Facility = facility,
                Team = team,
                CreatedBy = createdBy
            };

            // Act
            var result = _mapper.Map<BookingDto>(booking);

            // Assert
            Assert.Equal(booking.Id, result.Id);
            Assert.Equal(booking.FacilityId, result.FacilityId);
            Assert.Equal(booking.Facility.Name, result.FacilityName);
            Assert.Equal(booking.TeamId, result.TeamId);
            Assert.Equal(booking.Team.Name, result.TeamName);
            Assert.Equal(booking.StartTime, result.StartTime);
            Assert.Equal(booking.EndTime, result.EndTime);
            Assert.Equal(booking.CreatedById, result.CreatedById);
            Assert.Equal($"{createdBy.FirstName} {createdBy.LastName}", result.CreatedByName);
            Assert.Equal(2.0, result.DurationHours);
        }

        [Fact]
        public void Map_CreateBookingDto_To_Booking_ShouldMapAllProperties()
        {
            // Arrange
            var createDto = new CreateBookingDto
            {
                FacilityId = 1,
                TeamId = 1,
                StartTime = new DateTime(2025, 1, 1, 10, 0, 0),
                EndTime = new DateTime(2025, 1, 1, 12, 0, 0)
            };

            // Act
            var result = _mapper.Map<Booking>(createDto);

            // Assert
            Assert.Equal(createDto.FacilityId, result.FacilityId);
            Assert.Equal(createDto.TeamId, result.TeamId);
            Assert.Equal(createDto.StartTime, result.StartTime);
            Assert.Equal(createDto.EndTime, result.EndTime);
        }

        #endregion

        #region Membership Mappings

        [Fact]
        public void Map_Membership_To_MembershipDto_ShouldMapAllProperties()
        {
            // Arrange
            var person = new Person { Id = 1, FirstName = "John", LastName = "Doe" };
            var club = new Club { Id = 1, Name = "Football Club" };

            var membership = new Membership
            {
                Id = 1,
                PersonId = 1,
                ClubId = 1,
                Amount = 100.00m,
                DueDate = new DateTime(2025, 12, 31),
                PaymentStatus = PaymentStatus.Unpaid,
                Person = person,
                Club = club
            };

            // Act
            var result = _mapper.Map<MembershipDto>(membership);

            // Assert
            Assert.Equal(membership.Id, result.Id);
            Assert.Equal(membership.PersonId, result.PersonId);
            Assert.Equal($"{person.FirstName} {person.LastName}", result.PersonName);
            Assert.Equal(membership.ClubId, result.ClubId);
            Assert.Equal(club.Name, result.ClubName);
            Assert.Equal(membership.Amount, result.Amount);
            Assert.Equal(membership.DueDate, result.DueDate);
            Assert.Equal(membership.PaymentStatus, result.PaymentStatus);
            Assert.True(result.DaysUntilDue <= 366); // Depends on current date
        }

        [Fact]
        public void Map_CreateMembershipDto_To_Membership_ShouldMapAllProperties()
        {
            // Arrange
            var createDto = new CreateMembershipDto
            {
                PersonId = 1,
                ClubId = 1,
                Amount = 150.00m,
                DueDate = new DateTime(2025, 6, 30),
                PaymentStatus = PaymentStatus.Paid
            };

            // Act
            var result = _mapper.Map<Membership>(createDto);

            // Assert
            Assert.Equal(createDto.PersonId, result.PersonId);
            Assert.Equal(createDto.ClubId, result.ClubId);
            Assert.Equal(createDto.Amount, result.Amount);
            Assert.Equal(createDto.DueDate, result.DueDate);
            Assert.Equal(createDto.PaymentStatus, result.PaymentStatus);
        }

        [Fact]
        public void Map_UpdateMembershipStatusDto_To_Membership_ShouldMapOnlyNonNullProperties()
        {
            // Arrange
            var existingMembership = new Membership
            {
                Id = 1,
                PersonId = 1,
                ClubId = 1,
                Amount = 100.00m,
                PaymentStatus = PaymentStatus.Unpaid
            };

            var updateDto = new UpdateMembershipStatusDto
            {
                PaymentStatus = PaymentStatus.Paid
            };

            // Act
            var result = _mapper.Map(updateDto, existingMembership);

            // Assert
            Assert.Equal(PaymentStatus.Paid, result.PaymentStatus);
            Assert.Equal(100.00m, result.Amount); // Should remain unchanged
        }

        #endregion

        #region Callout Mappings

        [Fact]
        public void Map_Callout_To_CalloutDto_ShouldMapAllProperties()
        {
            // Arrange
            var facility = new Facility { Id = 1, Name = "Main Field" };
            var team = new Team { Id = 1, Name = "First Team" };
            var person = new Person { Id = 1, FirstName = "John", LastName = "Coach" };

            var booking = new Booking
            {
                Id = 1,
                Facility = facility,
                Team = team,
                StartTime = new DateTime(2025, 1, 1, 10, 0, 0),
                CreatedBy = person
            };

            var callout = new Callout
            {
                Id = 1,
                BookingId = 1,
                SentAt = new DateTime(2025, 1, 1, 9, 0, 0),
                Message = "Practice today",
                Booking = booking,
                Attendances = new List<Attendance>
                {
                    new Attendance { Id = 1 },
                    new Attendance { Id = 2 },
                    new Attendance { Id = 3 }
                }
            };

            // Act
            var result = _mapper.Map<CalloutDto>(callout);

            // Assert
            Assert.Equal(callout.Id, result.Id);
            Assert.Equal(callout.BookingId, result.BookingId);
            Assert.Equal(callout.SentAt, result.SentAt);
            Assert.Equal(callout.Message, result.Message);
            Assert.Equal(facility.Name, result.FacilityName);
            Assert.Equal(team.Name, result.TeamName);
            Assert.Equal(booking.StartTime, result.BookingStartTime);
            Assert.Equal(callout.Attendances.Count, result.AttendanceCount);
        }

        [Fact]
        public void Map_Callout_To_CalloutDto_WithEmptyAttendances_ShouldMapAttendanceCountToZero()
        {
            // Arrange
            var facility = new Facility { Id = 1, Name = "Main Field" };
            var team = new Team { Id = 1, Name = "First Team" };
            var booking = new Booking
            {
                Id = 1,
                Facility = facility,
                Team = team,
                StartTime = new DateTime(2025, 1, 1, 10, 0, 0)
            };

            var callout = new Callout
            {
                Id = 1,
                BookingId = 1,
                SentAt = new DateTime(2025, 1, 1, 9, 0, 0),
                Booking = booking,
                Attendances = new List<Attendance>()
            };

            // Act
            var result = _mapper.Map<CalloutDto>(callout);

            // Assert
            Assert.Equal(0, result.AttendanceCount);
        }

        [Fact]
        public void Map_CreateCalloutDto_To_Callout_ShouldMapAllProperties()
        {
            // Arrange
            var createDto = new CreateCalloutDto
            {
                BookingId = 1,
                Message = "Emergency practice"
            };

            // Act
            var result = _mapper.Map<Callout>(createDto);

            // Assert
            Assert.Equal(createDto.BookingId, result.BookingId);
            Assert.Equal(createDto.Message, result.Message);
        }

        #endregion

        #region Negative Test Cases

        [Fact]
        public void Map_NullClub_To_ClubDto_ShouldReturnNull()
        {
            // Arrange
            Club? club = null;

            // Act & Assert
            var result = _mapper.Map<ClubDto>(club);
            Assert.Null(result);
        }

        [Fact]
        public void Map_NullPerson_To_PersonDto_ShouldReturnNull()
        {
            // Arrange
            Person? person = null;

            // Act & Assert
            var result = _mapper.Map<PersonDto>(person);
            Assert.Null(result);
        }

        [Fact]
        public void Map_NullTeam_To_TeamDto_ShouldReturnNull()
        {
            // Arrange
            Team? team = null;

            // Act & Assert
            var result = _mapper.Map<TeamDto>(team);
            Assert.Null(result);
        }

        [Fact]
        public void Map_NullBooking_To_BookingDto_ShouldReturnNull()
        {
            // Arrange
            Booking? booking = null;

            // Act & Assert
            var result = _mapper.Map<BookingDto>(booking);
            Assert.Null(result);
        }

        [Fact]
        public void Map_NullMembership_To_MembershipDto_ShouldReturnNull()
        {
            // Arrange
            Membership? membership = null;

            // Act & Assert
            var result = _mapper.Map<MembershipDto>(membership);
            Assert.Null(result);
        }

        [Fact]
        public void Map_NullCallout_To_CalloutDto_ShouldReturnNull()
        {
            // Arrange
            Callout? callout = null;

            // Act & Assert
            var result = _mapper.Map<CalloutDto>(callout);
            Assert.Null(result);
        }

        #endregion

        #region Edge Cases

        [Fact]
        public void Map_Person_WithNullCollections_ShouldHandleProperly()
        {
            // Arrange
            var person = new Person
            {
                Id = 1,
                FirstName = "John",
                LastName = "Doe",
                PersonTeams = null!,
                GuardianChildren = null!,
                GuardianOf = null!
            };

            // Act
            var result = _mapper.Map<PersonDto>(person);

            // Assert
            Assert.Equal(person.Id, result.Id);
            Assert.Equal(person.FirstName, result.FirstName);
            Assert.Equal(person.LastName, result.LastName);
        }

        [Fact]
        public void Map_Team_WithEmptyCollections_ShouldMapMemberCountToZero()
        {
            // Arrange
            var sport = new Sport { Id = 1, Name = "Football" };
            var ageGroup = new AgeGroup { Id = 1, Name = "U-18", Sport = sport };
            var team = new Team
            {
                Id = 1,
                Name = "Youth Team",
                AgeGroupId = 1,
                AgeGroup = ageGroup,
                PersonTeams = new List<PersonTeam>(),
                Bookings = new List<Booking>()
            };

            // Act
            var result = _mapper.Map<TeamDto>(team);

            // Assert
            Assert.Equal(0, result.MemberCount);
        }

        [Fact]
        public void Map_Callout_WithEmptyAttendances_ShouldMapAttendanceCountToZero()
        {
            // Arrange
            var booking = new Booking { Id = 1 };
            var callout = new Callout
            {
                Id = 1,
                BookingId = 1,
                Booking = booking,
                Attendances = new List<Attendance>()
            };

            // Act
            var result = _mapper.Map<CalloutDto>(callout);

            // Assert
            Assert.Equal(0, result.AttendanceCount);
        }

        #endregion
    }
}