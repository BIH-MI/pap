// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
// 
//     http://www.apache.org/licenses/LICENSE-2.0
// 
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

using AutoMapper;
using PAP.Domain.Models.PAP.Committee;
using PAP.Domain.Models.PAP.Request;
using PAP.Domain.Models.PAP.User;
using PAP.Web.Extensions;
using PAP.Web.Models.ViewModels.Committee;

namespace PAP.Web.Models.Profiles
{
    public class CommitteeProfile : Profile
    {
        public static readonly string CURRENTUSEREMAIL = "currentUserEmail";

        public CommitteeProfile()
        {
            CreateMap<CommitteeComment, CommitteeCommentViewModel>();

            CreateMap<Person, CommitteeMemberViewModel>();

            CreateMap<Project, BaseCommitteeViewModel>()
                .ForMember(dest => dest.Actions, opt => opt.Ignore())
                .ForMember(dest => dest.CommitteeComment, opt => opt.MapFrom(s => s.InternalComment))
                .ForMember(dest => dest.Approved, opt => opt.MapFrom(s => s.Approved))
                ;

            CreateMap<Project, IndexCommitteeViewModel>()
                .IncludeBase<Project, BaseCommitteeViewModel>()
                .ForMember(dest => dest.Actions, opt => opt.Ignore())

                .ForMember(dest => dest.DateApproved, opt => opt.Ignore())
                .ForMember(dest => dest.VotesTotal, opt => opt.MapFrom(src => src.LastVotes.Count()))

                .ForMember(dest => dest.CurrentUserCoordinator, opt => opt.MapFrom((src, dst, _, context)
                    => src.Coordinators.Any(m => m.Email.Equals(context.Items[CURRENTUSEREMAIL]))))

                .ForMember(dest => dest.CurrentUserComittee, opt => opt.MapFrom((src, dst, _, context)
                    => src.CommitteeMembers.Any(m => m.Email.Equals(context.Items[CURRENTUSEREMAIL]))))

                .ForMember(dest => dest.CurrentUserVoted, opt => opt.MapFrom((src, dst, _, context)
                    => src.CommitteeMembers.Any(m => m.Email.Equals(context.Items[CURRENTUSEREMAIL]))
                    && !src.OpenVotes.Any(v => v.Person.Email.Equals(context.Items[CURRENTUSEREMAIL]))))

                .ForMember(dest => dest.IsAccessable, opt => opt.MapFrom((src, dst, _, context)
                    => src.Status == ProjectStatus.InCommittee && src.CommitteeMembers.Union(src.Coordinators)
                                           .Any(m => m.Email.Equals(context.Items[CURRENTUSEREMAIL]))))
                
                ;

            CreateMap<Project, CreateCommitteeCommentViewModel>()
                .ForMember(dest => dest.Actions, opt => opt.Ignore())
                .ForMember(dest => dest.Text, opt => opt.Ignore())
                .ForMember(dest => dest.MentionedUserIds, opt => opt.Ignore())
                ;


            CreateMap<Project, DetailsCommitteeViewModel>()
                .IncludeBase<Project, BaseCommitteeViewModel>()
                .ForMember(dest => dest.Actions, opt => opt.Ignore())

                .ForMember(dest => dest.VoteDeadline, opt => opt.MapFrom(src => src.VoteDeadline))
                .ForMember(dest => dest.CommitteeComments, opt => opt.MapFrom(src => src.CommitteeComments))

                .ForMember(dest => dest.VotesCluster, opt => opt.MapFrom((src, dest, _, ctx) => src.ToVotesCluster(ctx.Mapper)))

                .ForMember(dest => dest.UserComment, opt => opt.MapFrom(project => project))
                .ForMember(m => m.UserVote, opt => opt.Ignore())
                .ForMember(m => m.CanComment, opt => opt.Ignore())
                .ForMember(m => m.Mentionable, opt => opt.Ignore())
                .AfterMap((src, dest, context) =>
                {
                    dest.VotesCluster.ForEach(v => v.Value.ForEach(a => a.MemberPersonId = 0));
                })
                ;

            CreateMap<Project, OpenCommitteeViewModel>()
                .ForMember(dest => dest.Actions, opt => opt.Ignore())
                .ForMember(m => m.Comment, opt => opt.MapFrom(s => s.InternalComment))
                .ForMember(m => m.Members, opt => opt.Ignore())
                .ForMember(m => m.CommitteeMembers, opt => opt.MapFrom(s => s.LastVotes.Select(m => m.PersonID).ToArray()))
                .ForMember(m => m.VoteDeadline, opt => opt.MapFrom(s => s.VoteDeadline))
                .ForMember(m => m.GremiumList, opt => opt.Ignore())
                .ForMember(m => m.EligibleMemberIds, opt => opt.Ignore())
                ;

            CreateMap<Project, CloseCommitteeViewModel>()
                .ForMember(dest => dest.Actions, opt => opt.Ignore());
            CreateMap<Project, ReminderCommitteeViewModel>()
                .ForMember(dest => dest.Actions, opt => opt.Ignore());

            CreateMap<VoteStatus, KeyValuePair<string, string>>()
                .ConstructUsing((opt, c) => new KeyValuePair<string, string>(opt.ToString(), c.Mapper.Map<string>(opt)));

            CreateMap<Vote, VoteViewModel>()
                .ForMember(dest => dest.Actions, opt => opt.Ignore())
                .ForMember(dest => dest.ID, opt => opt.MapFrom(src => src.Project.ID))
                .ForMember(dest => dest.Tenant, opt => opt.MapFrom(src => src.Project.Tenant))
                .ForMember(dest => dest.PublicID, opt => opt.MapFrom(src => src.Project.PublicID))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Project.Name))
                .ForMember(dest => dest.CommitteeMember, opt => opt.MapFrom(src => src.Person.FullName))
                .ForMember(dest => dest.VoteDate, opt => opt.MapFrom(src => src.DateVoted))
                .ForMember(dest => dest.MemberPersonId, opt => opt.MapFrom(src => src.PersonID))
                .ForMember(dest => dest.PetName, opt => opt.Ignore())
                .ForMember(dest => dest.CommitteeLabel,
                    opt => opt.MapFrom(src =>
                    src.Person.PersonLabels
                            .Where(l => l.LabelType == LabelType.VoteSubstituteLabel && l.ProjectID == src.ProjectID)
                            .Select(l => l.Label)
                            .FirstOrDefault() ?? string.Empty
                    ))
                ;

            CreateMap<Vote, CreateVoteViewModel>()
                .ForMember(dest => dest.Actions, opt => opt.Ignore())
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => Enum.Parse(typeof(VoteStatus), src.Status.ToString())))
                .ForMember(dest => dest.CommitteeMember, opt => opt.MapFrom(src => src.Person.FullName))
                .ForMember(dest => dest.CommitteePersonId, opt => opt.MapFrom(src => src.PersonID))
                .ForMember(dest => dest.ID, opt => opt.MapFrom(src => src.Project.ID))
                .ForMember(dest => dest.Tenant, opt => opt.MapFrom(src => src.Project.Tenant))
                .ForMember(dest => dest.PublicID, opt => opt.MapFrom(src => src.Project.PublicID))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Project.Name))
                .ForMember(dest => dest.Comment, opt => opt.MapFrom(src => string.Empty))
                .ForMember(m => m.VoteDate, opt => opt.Ignore())
                .ForMember(m => m.VoteOptions, opt => opt.Ignore())
                .ForMember(dest => dest.PetName, opt => opt.Ignore())
                .ForMember(dest => dest.MemberPersonId, opt => opt.MapFrom(src => src.PersonID))
                .ForMember(dest => dest.CommitteeLabel,
                    opt => opt.MapFrom(src =>
                    src.Person.PersonLabels
                            .Where(l => l.LabelType == LabelType.VoteSubstituteLabel && l.ProjectID == src.ProjectID)
                            .Select(l => l.Label)
                            .FirstOrDefault() ?? string.Empty
                    ))
                .ReverseMap()
                ;

            CreateMap<Vote, ReminderVoteViewModel>()
                .IncludeBase<Vote, VoteViewModel>()
                .ForMember(dest => dest.Actions, opt => opt.Ignore())
                .ForMember(dest => dest.ID, opt => opt.MapFrom(src => src.Project.ID))
                .ForMember(dest => dest.Tenant, opt => opt.MapFrom(src => src.Project.Tenant))
                .ForMember(dest => dest.PublicID, opt => opt.MapFrom(src => src.Project.PublicID))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Project.Name))
                .ForMember(dest => dest.PetName, opt => opt.Ignore())

                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Person.Email))
                .ForMember(dest => dest.VoterId, opt => opt.MapFrom(src => src.Person.ID))
                .ForMember(dest => dest.Selected, opt => opt.MapFrom(src => src.Status == VoteStatus.Open && !src.DateVoted.HasValue))
                .ForMember(dest => dest.LastReminder, opt => opt.MapFrom(src => src.Person.LastReminder.Where(x => x.Project.ID == src.ProjectID)
                            .OrderByDescending(y => y.DateCreated)
                            .Select(x => x.DateCreated)
                            .FirstOrDefault()));
        }
    }
}
