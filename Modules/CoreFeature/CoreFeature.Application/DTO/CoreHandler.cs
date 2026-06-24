using AutoMapper;
using HRMS.Core.Telemetry.Exceptions;
using HRMS.Shared.Application.Constants;
using HRMS.Shared.Application.DTOs;
using CoreFeature.Application.Repository;
using CoreFeature.Domain;
using MediatR;
using Microsoft.AspNetCore.Http;
using System.Linq;

namespace CoreFeature.Application.DTO
{
    // ---------- ON-01 / ON-04 / ON-05: Get Onboarding Info ----------
    public class GetOnboardingInfoHandler : IRequestHandler<GetOnboardingInfoRequest, BaseResponse<GetOnboardingInfoResponse>>
    {
        private readonly IMapper _mapper;
        private readonly IOnboardingRepository _onboardingRepository;

        public GetOnboardingInfoHandler(IMapper mapper, IOnboardingRepository onboardingRepository)
        {
            _mapper = mapper;
            _onboardingRepository = onboardingRepository;
        }

        public async Task<BaseResponse<GetOnboardingInfoResponse>> Handle(GetOnboardingInfoRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var userId = request.RequestParam.UserId ?? "DEMO_USER_ID";

            var onboarding = await _onboardingRepository.GetOnboardingByUserIdWithTrackingAsync(userId);

            // Auto-seed onboarding info for the user if not found
            if (onboarding == null)
            {
                onboarding = new OnboardingEmployee
                {
                    UserId = userId,
                    FullName = "Alex New Joiner",
                    ProfilePicture = "https://images.unsplash.com/photo-1534528741775-53994a69daeb?auto=format&fit=crop&q=80&w=256",
                    Designation = "Software Engineer",
                    Department = "Engineering",
                    ManagerName = "Michael Manager",
                    BuddyName = "Jessica Buddy",
                    JoiningDate = DateTime.UtcNow.AddDays(-2),
                    ProgressPercentage = 0,
                    Status = OnboardingStatus.InProgress,
                    CreatedOn = DateTime.UtcNow
                };

                // Seed Checklist Tasks
                onboarding.Tasks = new List<OnboardingTask>
                {
                    new OnboardingTask { Title = "Submit signed offer letter", Description = "Upload your signed offer document.", Phase = TaskPhase.PreJoining, Priority = TaskPriority.High, DueDate = DateTime.UtcNow.AddDays(-3), IsCompleted = true, CompletedOn = DateTime.UtcNow.AddDays(-3) },
                    new OnboardingTask { Title = "Upload tax forms", Description = "Submit tax setup details (Form W-4 or Form 12BB).", Phase = TaskPhase.PreJoining, Priority = TaskPriority.High, DueDate = DateTime.UtcNow.AddDays(-2), IsCompleted = true, CompletedOn = DateTime.UtcNow.AddDays(-2) },
                    new OnboardingTask { Title = "Provide bank account details", Description = "Provide direct deposit bank details.", Phase = TaskPhase.PreJoining, Priority = TaskPriority.Medium, DueDate = DateTime.UtcNow.AddDays(-1), IsCompleted = false },
                    new OnboardingTask { Title = "Laptop hardware setup", Description = "Configure development laptop and verify permissions.", Phase = TaskPhase.Day1, Priority = TaskPriority.High, DueDate = DateTime.UtcNow, IsCompleted = false },
                    new OnboardingTask { Title = "HR orientation session", Description = "Attend onboarding HR briefing.", Phase = TaskPhase.Day1, Priority = TaskPriority.High, DueDate = DateTime.UtcNow, IsCompleted = false },
                    new OnboardingTask { Title = "Review documentation", Description = "Go through the WorkFlow user guide.", Phase = TaskPhase.Week1, Priority = TaskPriority.Low, DueDate = DateTime.UtcNow.AddDays(3), IsCompleted = false },
                    new OnboardingTask { Title = "Introductory call with Buddy", Description = "Sync up with your onboarding buddyJessica.", Phase = TaskPhase.Week1, Priority = TaskPriority.Medium, DueDate = DateTime.UtcNow.AddDays(4), IsCompleted = false },
                    new OnboardingTask { Title = "Information Security training", Description = "Complete mandatory security training.", Phase = TaskPhase.Week2, Priority = TaskPriority.High, DueDate = DateTime.UtcNow.AddDays(7), IsCompleted = false }
                };

                // Recalculate initial progress
                int completed = onboarding.Tasks.Count(t => t.IsCompleted);
                onboarding.ProgressPercentage = Math.Round((double)completed / onboarding.Tasks.Count * 100);

                // Seed Welcome Messages
                onboarding.WelcomeMessages = new List<WelcomeMessage>
                {
                    new WelcomeMessage { SenderName = "John Doe", SenderRole = "CEO", Message = "Welcome to WorkFlow! We are thrilled to have you join our team as we build the future of people operations.", VideoUrl = "https://www.w3schools.com/html/mov_bbb.mp4" },
                    new WelcomeMessage { SenderName = "Michael Manager", SenderRole = "Engineering Manager", Message = "Great to have you on board! The team is excited to collaborate with you. Let's catch up on Day 1 for a sync.", VideoUrl = "" },
                    new WelcomeMessage { SenderName = "Jessica Buddy", SenderRole = "Onboarding Buddy", Message = "Hey Alex! I'm here to help you get settled, answer any questions, and show you around. Ping me anytime!", VideoUrl = "" }
                };

                // Seed Relocation Info
                onboarding.RelocationInfo = new RelocationSupport
                {
                    VisaStatus = "Approved (H-1B / Employment Visa)",
                    AccommodationDetails = "Corporate housing reserved for 14 days at Grand Residency, Suite 402.",
                    TravelDetails = "Flight AI-101 booked for June 21, 2026. Boarding pass sent.",
                    AllowanceAmount = 2500,
                    LocalBuddyName = "Jessica Buddy",
                    LocalBuddyContact = "+1 (555) 019-2834",
                    Tickets = new List<RelocationTicket>
                    {
                        new RelocationTicket { Subject = "Flight booking confirmation", Status = "Resolved" },
                        new RelocationTicket { Subject = "Accommodation check-in instructions", Status = "Open" }
                    }
                };

                // Seed Team Intros
                onboarding.TeamIntroductions = new List<TeamIntroduction>
                {
                    new TeamIntroduction { Name = "Michael Manager", Role = "Engineering Manager", Bio = "Tech lead with a love for system design, scalability, and clean modular monoliths.", Expertise = "Architectures, Cloud Platforms, PostgreSQL", FunFact = "I roast my own coffee beans and cycle 50km every weekend." },
                    new TeamIntroduction { Name = "Jessica Buddy", Role = "Senior UI Engineer", Bio = "Frontend specialist focusing on high-performance web applications and accessibility.", Expertise = "Next.js, TypeScript, React, Tailwind CSS", FunFact = "I play acoustic guitar and can speak four languages." },
                    new TeamIntroduction { Name = "Sarah Employee", Role = "Product Designer", Bio = "Design thinker passionate about mobile-first user experiences and user journey research.", Expertise = "UI/UX, Figma, User Testing", FunFact = "I collect vintage vinyl records and love hiking." }
                };

                onboarding = await _onboardingRepository.AddItemAsync(onboarding);
            }

            if (onboarding != null && string.IsNullOrEmpty(onboarding.ProfilePicture))
            {
                onboarding.ProfilePicture = "https://images.unsplash.com/photo-1534528741775-53994a69daeb?auto=format&fit=crop&q=80&w=256";
                await _onboardingRepository.UpdateOnboardingAsync(onboarding);
            }

            var response = new BaseResponse<GetOnboardingInfoResponse>
            {
                Data = _mapper.Map<GetOnboardingInfoResponse>(onboarding),
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };

            return response;
        }
    }

    // ---------- ON-02: Complete onboarding task ----------
    public class CompleteOnboardingTaskHandler : IRequestHandler<CompleteOnboardingTaskRequest, BaseResponse<CompleteOnboardingTaskResponse>>
    {
        private readonly IOnboardingRepository _onboardingRepository;

        public CompleteOnboardingTaskHandler(IOnboardingRepository onboardingRepository)
        {
            _onboardingRepository = onboardingRepository;
        }

        public async Task<BaseResponse<CompleteOnboardingTaskResponse>> Handle(CompleteOnboardingTaskRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var userId = request.RequestParam.UserId ?? "DEMO_USER_ID";
            var taskId = request.RequestParam.TaskId;

            var onboarding = await _onboardingRepository.GetOnboardingByUserIdWithTrackingAsync(userId);
            if (onboarding == null)
                throw new NotFoundException(string.Format(Messaging.NotFound, nameof(OnboardingEmployee)));

            var task = onboarding.Tasks.FirstOrDefault(t => t.Id == taskId);
            if (task == null)
                throw new NotFoundException($"Task with ID '{taskId}' not found.");

            if (!task.IsCompleted)
            {
                task.IsCompleted = true;
                task.CompletedOn = DateTime.UtcNow;

                int completedCount = onboarding.Tasks.Count(t => t.IsCompleted);
                onboarding.ProgressPercentage = Math.Round((double)completedCount / onboarding.Tasks.Count * 100);

                await _onboardingRepository.UpdateOnboardingAsync(onboarding);
            }

            return new BaseResponse<CompleteOnboardingTaskResponse>
            {
                Data = new CompleteOnboardingTaskResponse
                {
                    TaskId = taskId,
                    IsCompleted = task.IsCompleted,
                    NewProgressPercentage = onboarding.ProgressPercentage
                },
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };
        }
    }

    // ---------- ON-06: Complete onboarding flow ----------
    public class CompleteOnboardingHandler : IRequestHandler<CompleteOnboardingRequest, BaseResponse<CompleteOnboardingResponse>>
    {
        private readonly IOnboardingRepository _onboardingRepository;
        private readonly IEmployeeRepository _employeeRepository;

        public CompleteOnboardingHandler(IOnboardingRepository onboardingRepository, IEmployeeRepository employeeRepository)
        {
            _onboardingRepository = onboardingRepository;
            _employeeRepository = employeeRepository;
        }

        public async Task<BaseResponse<CompleteOnboardingResponse>> Handle(CompleteOnboardingRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var userId = request.RequestParam.UserId ?? "DEMO_USER_ID";

            var onboarding = await _onboardingRepository.GetOnboardingByUserIdWithTrackingAsync(userId);
            if (onboarding == null)
                throw new NotFoundException(string.Format(Messaging.NotFound, nameof(OnboardingEmployee)));

            onboarding.Status = OnboardingStatus.Completed;
            onboarding.ProgressPercentage = 100;
            foreach (var t in onboarding.Tasks)
            {
                if (!t.IsCompleted)
                {
                    t.IsCompleted = true;
                    t.CompletedOn = DateTime.UtcNow;
                }
            }
            await _onboardingRepository.UpdateOnboardingAsync(onboarding);

            // Update user/employee status in roster
            var employees = await _employeeRepository.GetTeamMembersWithCountAsync(new GetTeamMembersRequest());
            var matched = employees.result.FirstOrDefault(e => e.Id == userId);
            if (matched != null)
            {
                matched.EmploymentStatus = "Active";
                await _employeeRepository.UpdateItemAsync(matched.Id, matched);
            }

            return new BaseResponse<CompleteOnboardingResponse>
            {
                Data = new CompleteOnboardingResponse { UserId = userId, Status = "Completed" },
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };
        }
    }

    // ---------- TM-01: Get Team Members ----------
    public class GetTeamMembersHandler : IRequestHandler<GetTeamMembersRequest, BaseResponsePagination<GetTeamMembersResponse>>
    {
        private readonly IMapper _mapper;
        private readonly IEmployeeRepository _employeeRepository;

        public GetTeamMembersHandler(IMapper mapper, IEmployeeRepository employeeRepository)
        {
            _mapper = mapper;
            _employeeRepository = employeeRepository;
        }

        public async Task<BaseResponsePagination<GetTeamMembersResponse>> Handle(GetTeamMembersRequest request, CancellationToken cancellationToken)
        {
            var result = await _employeeRepository.GetTeamMembersWithCountAsync(request);

            // Auto-seed team members if empty
            if (result.count == 0)
            {
                var employees = new List<Employee>
                {
                    new Employee { Id = "DEMO_USER_ID", FullName = "Alex New Joiner", Designation = "Software Engineer", Department = "Engineering", EmploymentStatus = "Onboarding", Email = "alex.joiner@company.com", ManagerUserId = "MGR_001", ManagerName = "Michael Manager", Country = "US", CreatedOn = DateTime.UtcNow },
                    new Employee { Id = "EMP_001", FullName = "Sarah Employee", Designation = "Senior Software Engineer", Department = "Engineering", EmploymentStatus = "Active", Email = "sarah.emp@company.com", ManagerUserId = "MGR_001", ManagerName = "Michael Manager", Country = "US", CreatedOn = DateTime.UtcNow },
                    new Employee { Id = "MGR_001", FullName = "Michael Manager", Designation = "Engineering Manager", Department = "Engineering", EmploymentStatus = "Active", Email = "michael.mgr@company.com", ManagerUserId = "ADM_001", ManagerName = "Admin Executive", Country = "US", CreatedOn = DateTime.UtcNow },
                    new Employee { Id = "HR_001", FullName = "HR Specialist", Designation = "HR Director", Department = "People Operations", EmploymentStatus = "Active", Email = "hr@company.com", Country = "IN", CreatedOn = DateTime.UtcNow },
                    new Employee { Id = "ADM_001", FullName = "Admin User", Designation = "Chief Operations Officer", Department = "Administration", EmploymentStatus = "Active", Email = "admin@company.com", Country = "US", CreatedOn = DateTime.UtcNow }
                };

                foreach (var emp in employees)
                {
                    await _employeeRepository.AddItemAsync(emp);
                }

                result = await _employeeRepository.GetTeamMembersWithCountAsync(request);
            }

            var response = new BaseResponsePagination<GetTeamMembersResponse>
            {
                Data = new GetTeamMembersResponse
                {
                    TeamMembers = _mapper.Map<List<EmployeeItem>>(result.result)
                },
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };

            if (request.PageCriteria != null && request.PageCriteria.EnablePage)
            {
                response.Meta = new Meta
                {
                    Skip = request.PageCriteria.Skip,
                    Take = request.PageCriteria.PageSize,
                    TotalCount = result.count
                };
            }
            else
            {
                response.Meta = new Meta
                {
                    TotalCount = result.count
                };
            }

            return response;
        }
    }

    // ---------- Setup helper: Create Employee ----------
    public class CreateEmployeeHandler : IRequestHandler<CreateEmployeeRequest, BaseResponse<CreateEmployeeResponse>>
    {
        private readonly IMapper _mapper;
        private readonly IEmployeeRepository _employeeRepository;

        public CreateEmployeeHandler(IMapper mapper, IEmployeeRepository employeeRepository)
        {
            _mapper = mapper;
            _employeeRepository = employeeRepository;
        }

        public async Task<BaseResponse<CreateEmployeeResponse>> Handle(CreateEmployeeRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var employee = _mapper.Map<Employee>(request.RequestParam);

            employee = await _employeeRepository.AddItemAsync(employee);

            return new BaseResponse<CreateEmployeeResponse>
            {
                Data = new CreateEmployeeResponse
                {
                    EmployeeId = employee.Id,
                    FullName = employee.FullName
                },
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };
        }
    }

    // ---------- AT-01: Clock In ----------
    public class ClockInHandler : IRequestHandler<ClockInRequest, BaseResponse<ClockInResponse>>
    {
        private readonly IAttendanceRepository _attendanceRepository;
        private readonly IEmployeeRepository _employeeRepository;

        public ClockInHandler(IAttendanceRepository attendanceRepository, IEmployeeRepository employeeRepository)
        {
            _attendanceRepository = attendanceRepository;
            _employeeRepository = employeeRepository;
        }

        public async Task<BaseResponse<ClockInResponse>> Handle(ClockInRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var payload = request.RequestParam;
            var userId = payload.UserId ?? "DEMO_USER_ID";
            var today = DateTime.UtcNow.Date;

            // Check if already clocked in today
            var existing = await _attendanceRepository.GetActiveRecordForUserAsync(userId, today);
            if (existing != null && existing.ClockInTime.HasValue && !existing.ClockOutTime.HasValue)
            {
                throw new BadRequestException("You are already clocked in for today.");
            }

            var employees = await _employeeRepository.GetTeamMembersWithCountAsync(new GetTeamMembersRequest());
            var matchedEmployee = employees.result.FirstOrDefault(e => e.Id == userId);
            var fullName = matchedEmployee?.FullName ?? "Alex New Joiner";

            // Geolocation and IP Validation (Mock check for demo)
            bool locationVerified = payload.Latitude.HasValue && payload.Longitude.HasValue;
            bool ipValidated = !string.IsNullOrEmpty(payload.IpAddress);

            // Determine if Late (e.g. clock-in after 9:30 AM local time, for demo we just look at current UtcTime hour)
            var status = AttendanceStatus.Present;
            var hasException = false;
            var exceptionReason = "";

            if (DateTime.UtcNow.Hour >= 4) // UTC 4:00 AM is 9:30 AM IST (India local time)
            {
                status = AttendanceStatus.Late;
                hasException = true;
                exceptionReason = "Late clock-in (after 9:30 AM)";
            }

            var record = new AttendanceRecord
            {
                UserId = userId,
                FullName = fullName,
                Date = today,
                ClockInTime = DateTime.UtcNow,
                SelfieUrl = payload.SelfieUrl ?? "https://images.unsplash.com/photo-1534528741775-53994a69daeb",
                ClockInLatitude = payload.Latitude,
                ClockInLongitude = payload.Longitude,
                ClockInIpAddress = payload.IpAddress ?? "192.168.1.100",
                IsLocationVerified = locationVerified,
                IsIpValidated = ipValidated,
                ScheduledShift = "General Shift (9 AM - 6 PM)",
                Status = status,
                HasException = hasException,
                ExceptionReason = exceptionReason,
                CreatedOn = DateTime.UtcNow
            };

            record = await _attendanceRepository.AddItemAsync(record);

            return new BaseResponse<ClockInResponse>
            {
                Data = new ClockInResponse
                {
                    AttendanceId = record.Id,
                    ClockInTime = record.ClockInTime!.Value,
                    Success = true
                },
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };
        }
    }

    // ---------- AT-02: Clock Out ----------
    public class ClockOutHandler : IRequestHandler<ClockOutRequest, BaseResponse<ClockOutResponse>>
    {
        private readonly IAttendanceRepository _attendanceRepository;

        public ClockOutHandler(IAttendanceRepository attendanceRepository)
        {
            _attendanceRepository = attendanceRepository;
        }

        public async Task<BaseResponse<ClockOutResponse>> Handle(ClockOutRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var payload = request.RequestParam;
            var userId = payload.UserId ?? "DEMO_USER_ID";
            
            AttendanceRecord? record = null;
            if (!string.IsNullOrEmpty(payload.AttendanceId))
            {
                var all = await _attendanceRepository.GetAttendanceRecordsWithCountAsync(new GetAttendanceRequest
                {
                    RequestParam = new GetAttendanceDto { UserId = userId }
                });
                record = all.result.FirstOrDefault(r => r.Id == payload.AttendanceId);
            }
            else
            {
                record = await _attendanceRepository.GetActiveRecordForUserAsync(userId, DateTime.UtcNow.Date);
            }

            if (record == null)
                throw new NotFoundException("Active attendance record not found for today.");

            if (record.ClockOutTime.HasValue)
                throw new BadRequestException("You have already clocked out for today.");

            record.ClockOutTime = DateTime.UtcNow;
            
            // Calculate productive and overtime hours
            var diff = record.ClockOutTime.Value - record.ClockInTime!.Value;
            double totalHours = Math.Round(diff.TotalHours, 2);
            
            // Deduct 1 hr lunch break if worked > 5 hours
            double breakHours = totalHours > 5 ? 1.0 : 0.0;
            double productiveHours = Math.Max(0, totalHours - breakHours);
            double overtimeHours = productiveHours > 8.0 ? Math.Round(productiveHours - 8.0, 2) : 0.0;

            record.ProductiveHours = Math.Round(productiveHours, 2);
            record.BreakHours = breakHours;
            record.OvertimeHours = overtimeHours;

            await _attendanceRepository.UpdateItemAsync(record.Id, record);

            return new BaseResponse<ClockOutResponse>
            {
                Data = new ClockOutResponse
                {
                    AttendanceId = record.Id,
                    ClockOutTime = record.ClockOutTime.Value,
                    ProductiveHours = record.ProductiveHours,
                    OvertimeHours = record.OvertimeHours
                },
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };
        }
    }

    // ---------- AT-06: Reset Today Attendance ----------
    public class ResetTodayAttendanceHandler : IRequestHandler<ResetTodayAttendanceRequest, BaseResponse<ResetTodayAttendanceResponse>>
    {
        private readonly IAttendanceRepository _attendanceRepository;

        public ResetTodayAttendanceHandler(IAttendanceRepository attendanceRepository)
        {
            _attendanceRepository = attendanceRepository;
        }

        public async Task<BaseResponse<ResetTodayAttendanceResponse>> Handle(ResetTodayAttendanceRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null)
                throw new BadRequestException(string.Format(Messaging.InvalidRequest));

            var userId = request.RequestParam.UserId ?? "DEMO_USER_ID";
            var today = DateTime.UtcNow.Date;

            var existing = await _attendanceRepository.GetActiveRecordForUserAsync(userId, today);
            if (existing != null)
            {
                await _attendanceRepository.DeleteItemAsync(existing.Id);
            }

            return new BaseResponse<ResetTodayAttendanceResponse>
            {
                Data = new ResetTodayAttendanceResponse { Success = true },
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };
        }
    }

    // ---------- AT-03 / AT-05: Get Attendance Logs & Exceptions ----------
    public class GetAttendanceHandler : IRequestHandler<GetAttendanceRequest, BaseResponsePagination<GetAttendanceResponse>>
    {
        private readonly IMapper _mapper;
        private readonly IAttendanceRepository _attendanceRepository;
        private readonly IEmployeeRepository _employeeRepository;

        public GetAttendanceHandler(IMapper mapper, IAttendanceRepository attendanceRepository, IEmployeeRepository employeeRepository)
        {
            _mapper = mapper;
            _attendanceRepository = attendanceRepository;
            _employeeRepository = employeeRepository;
        }

        public async Task<BaseResponsePagination<GetAttendanceResponse>> Handle(GetAttendanceRequest request, CancellationToken cancellationToken)
        {
            var result = await _attendanceRepository.GetAttendanceRecordsWithCountAsync(request);

            // Auto-seed logs for the past 7 days for the demo user if missing or empty
            if (request.RequestParam != null && !string.IsNullOrEmpty(request.RequestParam.UserId))
            {
                var userId = request.RequestParam.UserId;
                var userLogs = await _attendanceRepository.GetAttendanceRecordsWithCountAsync(new GetAttendanceRequest
                {
                    RequestParam = new GetAttendanceDto { UserId = userId }
                });

                if (userLogs.count < 3)
                {
                    var employees = await _employeeRepository.GetTeamMembersWithCountAsync(new GetTeamMembersRequest());
                    var emp = employees.result.FirstOrDefault(e => e.Id == userId);
                    var fullName = emp?.FullName ?? "Alex New Joiner";

                    var baseDate = DateTime.UtcNow.Date;

                    // Seed 7 days back
                    for (int i = 7; i >= 1; i--)
                    {
                        var date = baseDate.AddDays(-i);
                        // Skip weekends
                        if (date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday)
                            continue;

                        // Check if record for this historical date already exists to prevent duplicate keys
                        var existingHistory = await _attendanceRepository.GetActiveRecordForUserAsync(userId, date);
                        if (existingHistory != null)
                            continue;

                        // Standard values
                        var clockIn = date.AddHours(9).AddMinutes(new Random().Next(0, 45)); // 9:00 AM - 9:45 AM
                        var clockOut = clockIn.AddHours(9); // 9 hours total (includes break)
                        
                        var status = clockIn.Hour == 9 && clockIn.Minute > 30 ? AttendanceStatus.Late : AttendanceStatus.Present;
                        var hasException = status == AttendanceStatus.Late;
                        var excReason = hasException ? "Late clock-in (after 9:30 AM)" : null;

                        var record = new AttendanceRecord
                        {
                            UserId = userId,
                            FullName = fullName,
                            Date = date,
                            ClockInTime = clockIn,
                            ClockOutTime = clockOut,
                            SelfieUrl = "https://images.unsplash.com/photo-1534528741775-53994a69daeb",
                            ClockInLatitude = 12.9716,
                            ClockInLongitude = 77.5946,
                            ClockInIpAddress = "192.168.1.102",
                            IsLocationVerified = true,
                            IsIpValidated = true,
                            ProductiveHours = 8.0,
                            BreakHours = 1.0,
                            OvertimeHours = 0.0,
                            ScheduledShift = "General Shift (9 AM - 6 PM)",
                            Status = status,
                            HasException = hasException,
                            ExceptionReason = excReason,
                            CreatedOn = date
                        };

                        await _attendanceRepository.AddItemAsync(record);
                    }

                    result = await _attendanceRepository.GetAttendanceRecordsWithCountAsync(request);
                }
            }

            var response = new BaseResponsePagination<GetAttendanceResponse>
            {
                Data = new GetAttendanceResponse
                {
                    Logs = _mapper.Map<List<AttendanceRecordItem>>(result.result)
                },
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };

            if (request.PageCriteria != null && request.PageCriteria.EnablePage)
            {
                response.Meta = new Meta
                {
                    Skip = request.PageCriteria.Skip,
                    Take = request.PageCriteria.PageSize,
                    TotalCount = result.count
                };
            }
            else
            {
                response.Meta = new Meta
                {
                    TotalCount = result.count
                };
            }

            return response;
        }
    }
}
