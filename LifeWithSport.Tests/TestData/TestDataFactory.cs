using System;
using System.Collections.Generic;
using LifeWithSport.Core.Models;

namespace LifeWithSport.Tests.TestData;

public static class TestDataFactory
{
    public static List<Club> GetClubs()
    {
        return new List<Club>
        {
            new Club
            {
                Id = 1,
                Name = "Göteborgs IF",
                Address = "Ullevi 1, Göteborg",
                ContactEmail = "info@gif.se",
                PhoneNumber = "031-123456"
            },
            new Club
            {
                Id = 2,
                Name = "Stockholms BK",
                Address = "Olympiastadion, Stockholm",
                ContactEmail = "info@sbk.se",
                PhoneNumber = "08-654321"
            }
        };
    }

    public static List<Sport> GetSports()
    {
        return new List<Sport>
        {
            new Sport
            {
                Id = 1,
                Name = "Fotboll",
                ClubId = 1,
                Club = GetClubs()[0]
            },
            new Sport
            {
                Id = 2,
                Name = "Ishockey",
                ClubId = 2,
                Club = GetClubs()[1]
            }
        };
    }

    public static List<AgeGroup> GetAgeGroups()
    {
        return new List<AgeGroup>
        {
            new AgeGroup
            {
                Id = 1,
                Code = "P19-01",
                Name = "Pojkar 19 år",
                MinBirthYear = 2005,
                MaxBirthYear = 2005,
                SportId = 1,
                Sport = GetSports()[0]
            },
            new AgeGroup
            {
                Id = 2,
                Code = "F17-01",
                Name = "Flickor 17 år",
                MinBirthYear = 2007,
                MaxBirthYear = 2007,
                SportId = 1,
                Sport = GetSports()[0]
            }
        };
    }

    public static List<Team> GetTeams()
    {
        return new List<Team>
        {
            new Team
            {
                Id = 1,
                Name = "GIF P19-01",
                Type = "A-Lag",
                AgeGroupId = 1,
                AgeGroup = GetAgeGroups()[0]
            },
            new Team
            {
                Id = 2,
                Name = "GIF F17-01",
                Type = "A-Lag",
                AgeGroupId = 2,
                AgeGroup = GetAgeGroups()[1]
            }
        };
    }

    public static List<Person> GetPersons()
    {
        return new List<Person>
        {
            new Person
            {
                Id = 1,
                FirstName = "Erik",
                LastName = "Andersson",
                BirthYear = 2005,
                Address = "Storgatan 1, Göteborg",
                Allergies = null,
                Email = "erik.andersson@email.com",
                Phone = "070-1234567",
                Role = PersonRole.Player
            },
            new Person
            {
                Id = 2,
                FirstName = "Anna",
                LastName = "Johansson",
                BirthYear = 2007,
                Address = "Lillgatan 2, Göteborg",
                Allergies = "Nötter",
                Email = "anna.johansson@email.com",
                Phone = "070-7654321",
                Role = PersonRole.Player
            },
            new Person
            {
                Id = 3,
                FirstName = "Lars",
                LastName = "Eriksson",
                BirthYear = 1980,
                Address = "Stationsgatan 3, Göteborg",
                Allergies = null,
                Email = "lars.eriksson@email.com",
                Phone = "070-9876543",
                Role = PersonRole.Coach
            },
            new Person
            {
                Id = 4,
                FirstName = "Maria",
                LastName = "Nilsson",
                BirthYear = 1975,
                Address = "Parkgatan 4, Göteborg",
                Allergies = null,
                Email = "maria.nilsson@email.com",
                Phone = "070-5432167",
                Role = PersonRole.SportManager
            }
        };
    }

    public static List<PersonTeam> GetPersonTeams()
    {
        return new List<PersonTeam>
        {
            new PersonTeam
            {
                PersonId = 1,
                TeamId = 1,
                RoleInTeam = "Spelare",
                Person = GetPersons()[0],
                Team = GetTeams()[0]
            },
            new PersonTeam
            {
                PersonId = 2,
                TeamId = 2,
                RoleInTeam = "Spelare",
                Person = GetPersons()[1],
                Team = GetTeams()[1]
            },
            new PersonTeam
            {
                PersonId = 3,
                TeamId = 1,
                RoleInTeam = "Tränare",
                Person = GetPersons()[2],
                Team = GetTeams()[0]
            }
        };
    }

    public static List<Facility> GetFacilities()
    {
        return new List<Facility>
        {
            new Facility
            {
                Id = 1,
                Name = "Ullevi Fotbollsplan",
                Owner = "Göteborgs Stad",
                Address = "Ullevi 1, Göteborg"
            },
            new Facility
            {
                Id = 2,
                Name = "Slottsskogsvallen",
                Owner = "Göteborgs Stad",
                Address = "Slottsskogen, Göteborg"
            }
        };
    }

    public static List<Booking> GetBookings()
    {
        return new List<Booking>
        {
            new Booking
            {
                Id = 1,
                FacilityId = 1,
                TeamId = 1,
                StartTime = DateTime.Parse("2025-11-10 10:00:00"),
                EndTime = DateTime.Parse("2025-11-10 12:00:00"),
                CreatedById = 4,
                Facility = GetFacilities()[0],
                Team = GetTeams()[0],
                CreatedBy = GetPersons()[3]
            },
            new Booking
            {
                Id = 2,
                FacilityId = 2,
                TeamId = 2,
                StartTime = DateTime.Parse("2025-11-11 14:00:00"),
                EndTime = DateTime.Parse("2025-11-11 16:00:00"),
                CreatedById = 4,
                Facility = GetFacilities()[1],
                Team = GetTeams()[1],
                CreatedBy = GetPersons()[3]
            }
        };
    }

    public static List<Membership> GetMemberships()
    {
        return new List<Membership>
        {
            new Membership
            {
                Id = 1,
                PersonId = 1,
                ClubId = 1,
                Amount = 500.00m,
                DueDate = DateTime.Parse("2025-12-31"),
                PaymentStatus = PaymentStatus.Paid,
                Person = GetPersons()[0],
                Club = GetClubs()[0]
            },
            new Membership
            {
                Id = 2,
                PersonId = 2,
                ClubId = 1,
                Amount = 450.00m,
                DueDate = DateTime.Parse("2025-12-31"),
                PaymentStatus = PaymentStatus.Unpaid,
                Person = GetPersons()[1],
                Club = GetClubs()[0]
            },
            new Membership
            {
                Id = 3,
                PersonId = 3,
                ClubId = 1,
                Amount = 0.00m,
                DueDate = DateTime.Parse("2025-12-31"),
                PaymentStatus = PaymentStatus.Paid,
                Person = GetPersons()[2],
                Club = GetClubs()[0]
            }
        };
    }

    public static List<Callout> GetCallouts()
    {
        return new List<Callout>
        {
            new Callout
            {
                Id = 1,
                BookingId = 1,
                SentAt = DateTime.Parse("2025-11-09 18:00:00"),
                Message = "Träning imorgon kl 10:00",
                Booking = GetBookings()[0]
            },
            new Callout
            {
                Id = 2,
                BookingId = 2,
                SentAt = DateTime.Parse("2025-11-10 12:00:00"),
                Message = "Match nästa helg",
                Booking = GetBookings()[1]
            }
        };
    }

    public static List<Attendance> GetAttendances()
    {
        return new List<Attendance>
        {
            new Attendance
            {
                Id = 1,
                CalloutId = 1,
                PersonId = 1,
                Status = AttendanceStatus.Accepted,
                Callout = GetCallouts()[0],
                Person = GetPersons()[0]
            },
            new Attendance
            {
                Id = 2,
                CalloutId = 1,
                PersonId = 3,
                Status = AttendanceStatus.Accepted,
                Callout = GetCallouts()[0],
                Person = GetPersons()[2]
            },
            new Attendance
            {
                Id = 3,
                CalloutId = 2,
                PersonId = 2,
                Status = AttendanceStatus.Declined,
                Callout = GetCallouts()[1],
                Person = GetPersons()[1]
            }
        };
    }
}