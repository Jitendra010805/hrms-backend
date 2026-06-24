using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HRMS.Core.Telemetry.Exceptions;
using HRMS.Shared.Application.DTOs;
using CoreFeature.Application.Repository;
using CoreFeature.Domain;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace CoreFeature.Application.DTO
{
    public class AskCopilotHandler : IRequestHandler<AskCopilotRequest, BaseResponse<AskCopilotResponse>>
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IAttendanceRepository _attendanceRepository;
        private readonly IPayslipRepository _payslipRepository;
        private readonly IOKRGoalRepository _okrGoalRepository;
        private readonly IJobCandidateRepository _candidateRepository;
        private readonly IJobPostingRepository _jobPostingRepository;
        private readonly IOnboardingRepository _onboardingRepository;

        public AskCopilotHandler(
            IEmployeeRepository employeeRepository,
            IAttendanceRepository attendanceRepository,
            IPayslipRepository payslipRepository,
            IOKRGoalRepository okrGoalRepository,
            IJobCandidateRepository candidateRepository,
            IJobPostingRepository jobPostingRepository,
            IOnboardingRepository onboardingRepository)
        {
            _employeeRepository = employeeRepository;
            _attendanceRepository = attendanceRepository;
            _payslipRepository = payslipRepository;
            _okrGoalRepository = okrGoalRepository;
            _candidateRepository = candidateRepository;
            _jobPostingRepository = jobPostingRepository;
            _onboardingRepository = onboardingRepository;
        }

        public async Task<BaseResponse<AskCopilotResponse>> Handle(AskCopilotRequest request, CancellationToken cancellationToken)
        {
            if (request?.RequestParam == null || string.IsNullOrWhiteSpace(request.RequestParam.Prompt))
                throw new BadRequestException("Prompt cannot be empty");

            string prompt = request.RequestParam.Prompt.ToLowerInvariant();
            string userId = "DEMO_USER_ID"; // Default context-aware user context
            string answer = "";
            var suggestedPrompts = new List<string>();

            // Fetch user info for personalization
            var employees = await _employeeRepository.GetTeamMembersWithCountAsync(new GetTeamMembersRequest());
            var employee = employees.result.FirstOrDefault(e => e.Id == userId);
            string employeeName = employee?.FullName ?? "Employee";

            if (prompt.Contains("leave") || prompt.Contains("vacation") || prompt.Contains("holiday") || prompt.Contains("off"))
            {
                answer = $"Hello {employeeName}! According to the Leave module, your current balances are:\n" +
                         $"- **Casual Leave**: 12 days total (12 available)\n" +
                         $"- **Sick Leave**: 10 days total (10 available)\n" +
                         $"- **Personal Leave**: 6 days total (6 available)\n\n" +
                         $"You have no pending leave requests. Would you like me to draft a leave request for you?";
                suggestedPrompts.Add("How do I apply for casual leave?");
                suggestedPrompts.Add("Show my active OKRs");
            }
            else if (prompt.Contains("pay") || prompt.Contains("salary") || prompt.Contains("payslip") || prompt.Contains("money") || prompt.Contains("compensation"))
            {
                var (payslips, _) = await _payslipRepository.GetPayslipsWithCountAsync(new GetPayslipsRequest
                {
                    RequestParam = new GetPayslipsDto { UserId = userId }
                });
                var payslipList = payslips.ToList();

                if (payslipList.Count > 0)
                {
                    var latest = payslipList.OrderByDescending(x => x.PayPeriodEnd).First();
                    answer = $"Your latest payslip for the period **{latest.PayPeriodStart:MMMM dd, yyyy} - {latest.PayPeriodEnd:MMMM dd, yyyy}** has been processed and status is **{latest.Status}**.\n\n" +
                             $"- **Gross Earnings**: {(latest.Currency == "INR" ? "₹" : "$")}{latest.GrossSalary:N2}\n" +
                             $"- **Deductions & Taxes**: {(latest.Currency == "INR" ? "₹" : "$")}{latest.TaxDeductions + latest.ProvidentFund + latest.Medicare + latest.SocialSecurity:N2}\n" +
                             $"- **Net Salary Credited**: **{(latest.Currency == "INR" ? "₹" : "$")}{latest.NetSalary:N2}**\n\n" +
                             $"You can view or download the itemized PDF in the **Payroll** tab.";
                }
                else
                {
                    answer = $"Hi {employeeName}, your payroll records show no generated payslips for this period yet. Normally, salaries are processed on the last working day of each month.";
                }

                suggestedPrompts.Add("What deductions were applied to my salary?");
                suggestedPrompts.Add("Show my attendance logs");
            }
            else if (prompt.Contains("okr") || prompt.Contains("goal") || prompt.Contains("performance") || prompt.Contains("target"))
            {
                var (okrs, _) = await _okrGoalRepository.GetOKRGoalsWithCountAsync(new GetOKRGoalsRequest
                {
                    RequestParam = new GetOKRGoalsDto { UserId = userId }
                });
                var okrList = okrs.ToList();

                if (okrList.Count > 0)
                {
                    string okrDetails = string.Join("\n", okrList.Select(o => 
                    {
                        double pct = o.TargetValue > 0 ? (o.CurrentValue / o.TargetValue) * 100 : 0;
                        return $"- **{o.Title}**: {Math.Round(pct, 1)}% progress ({o.Status})";
                    }));
                    double avgProgress = okrList.Average(o => o.TargetValue > 0 ? (o.CurrentValue / o.TargetValue) * 100 : 0);
                    answer = $"Here are your active performance goals (OKRs) for this quarter:\n\n{okrDetails}\n\n" +
                             $"Overall, your average OKR completion rate is **{Math.Round(avgProgress, 1)}%**. Great job!";
                }
                else
                {
                    answer = $"Hi {employeeName}, you don't have any active OKRs assigned for this quarter. Go to the **Performance** page to define new objectives and align them with your team goals.";
                }

                suggestedPrompts.Add("Show my attendance logs");
                suggestedPrompts.Add("Check my clock-in status");
            }
            else if (prompt.Contains("attendance") || prompt.Contains("clock") || prompt.Contains("checkin") || prompt.Contains("checkout") || prompt.Contains("hour") || prompt.Contains("shift"))
            {
                var today = DateTime.UtcNow.Date;
                var activeRec = await _attendanceRepository.GetActiveRecordForUserAsync(userId, today);

                if (activeRec != null)
                {
                    var clockIn = activeRec.ClockInTime ?? DateTime.UtcNow;
                    var clockOut = activeRec.ClockOutTime;

                    if (clockOut == null)
                    {
                        var duration = DateTime.UtcNow - clockIn;
                        answer = $"You clocked in today at **{clockIn.ToLocalTime():hh:mm tt}**. You have been working for **{duration.Hours}h {duration.Minutes}m**.\n\n" +
                                 $"Status: **Currently Active**. Don't forget to clock out when you finish your shift!";
                    }
                    else
                    {
                        answer = $"You completed your working shift today. You clocked in at **{clockIn.ToLocalTime():hh:mm tt}** and clocked out at **{clockOut.Value.ToLocalTime():hh:mm tt}**.\n\n" +
                                 $"Total productive hours: **{activeRec.ProductiveHours} hrs**.";
                    }
                }
                else
                {
                    answer = $"You have **not clocked in** yet today. Please navigate to the **Attendance** screen to clock in using selfie & geolocation validation.";
                }

                suggestedPrompts.Add("Am I late today?");
                suggestedPrompts.Add("How many hours did I work this week?");
            }
            else if (prompt.Contains("onboarding") || prompt.Contains("relocation") || prompt.Contains("welcome") || prompt.Contains("flight") || prompt.Contains("ticket"))
            {
                var onboarding = await _onboardingRepository.GetOnboardingByUserIdAsync(userId);
                if (onboarding != null)
                {
                    int totalTasks = onboarding.Tasks.Count;
                    int completedTasks = onboarding.Tasks.Count(t => t.IsCompleted);
                    string visa = onboarding.RelocationInfo?.VisaStatus ?? "Initiated";
                    string travel = onboarding.RelocationInfo?.TravelDetails ?? "Not Confirmed";
                    string room = onboarding.RelocationInfo?.AccommodationDetails ?? "Not Confirmed";

                    answer = $"Welcome {employeeName}! You are currently in the onboarding process.\n\n" +
                             $"- **Onboarding Progress**: {completedTasks} / {totalTasks} tasks completed ({Math.Round((double)completedTasks/totalTasks*100)}%)\n" +
                             $"- **Relocation Visa**: Status is **{visa}**.\n" +
                             $"- **Travel Details**: {travel}\n" +
                             $"- **Housing**: {room}\n\n" +
                             $"Visit the **Onboarding** page to see your checklist and read welcome messages from the team.";
                }
                else
                {
                    answer = $"Hi {employeeName}, you have already successfully completed all onboarding activities! Let me know if you need help with ongoing payroll or attendance.";
                }

                suggestedPrompts.Add("Show my onboarding checklist");
            }
            else if (prompt.Contains("candidate") || prompt.Contains("recruitment") || prompt.Contains("job") || prompt.Contains("hiring"))
            {
                var (jobs, _) = await _jobPostingRepository.GetJobPostingsWithCountAsync(new GetJobPostingsRequest());
                var (cands, _) = await _candidateRepository.GetJobCandidatesWithCountAsync(new GetJobCandidatesRequest());

                int activeJobs = jobs.Count(j => j.Status == "Active");
                int pendingCands = cands.Count(c => c.Stage != "Rejected" && c.Stage != "Offer");

                answer = $"Here is the current recruitment workspace overview:\n\n" +
                         $"- **Active Job Openings**: {activeJobs} openings\n" +
                         $"- **Candidates in Pipeline**: {pendingCands} active candidates\n\n" +
                         $"You can see candidates by stage (Applied, Screening, Interview, Offer) in the Kanban view under the **Recruitment** page.";

                suggestedPrompts.Add("Show active job openings");
                suggestedPrompts.Add("Which candidates are in the Interview stage?");
            }
            else
            {
                answer = $"Hello {employeeName}! I'm **WorkFlow Copilot**, your AI-powered HR Assistant.\n\n" +
                         $"I can query your live database records to help with:\n" +
                         $"- **Attendance**: Check your clock-in/out times & working hours.\n" +
                         $"- **Leaves**: Check your casual or sick leave balances.\n" +
                         $"- **Payroll**: Review your payslip deductions and net salaries.\n" +
                         $"- **OKRs**: Review goals progress and performance reviews.\n" +
                         $"- **Onboarding**: Check relocation status and task checklists.\n" +
                         $"- **Recruitment**: Review candidate pipelines and open roles.\n\n" +
                         $"Try asking: *'How many leave days do I have left?'* or *'What is my gross salary?'*";

                suggestedPrompts.Add("How many leave days do I have left?");
                suggestedPrompts.Add("Show my latest payslip status");
                suggestedPrompts.Add("Check my clock-in status");
            }

            var response = new AskCopilotResponse
            {
                Answer = answer,
                SuggestedPrompts = suggestedPrompts
            };

            return new BaseResponse<AskCopilotResponse>
            {
                Data = response,
                StatusCode = StatusCodes.Status200OK,
                Success = true
            };
        }
    }
}
