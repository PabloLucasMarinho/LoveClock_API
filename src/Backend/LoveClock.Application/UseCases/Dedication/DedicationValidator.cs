using System.Text.RegularExpressions;
using FluentValidation;
using LoveClock.Communication.Requests;
using LoveClock.Exceptions;

namespace LoveClock.Application.UseCases.Dedication
{
    public partial class DedicationValidator : AbstractValidator<RequestDedicationJson>
    {
        public DedicationValidator()
        {
            RuleFor(dedication => dedication.Name).NotEmpty().WithMessage(ResourceMessagesException.NAME_EMPTY);
            RuleFor(dedication => dedication.DedicatedName).NotEmpty().WithMessage(ResourceMessagesException.DEDICATED_NAME_EMPTY);
            RuleFor(dedication => dedication.LoveText).NotEmpty().WithMessage(ResourceMessagesException.LOVE_TEXT_EMPTY);
            RuleFor(dedication => dedication.DatingTime).Must(date => date != default).WithMessage(ResourceMessagesException.DATING_DATE_EMPTY)
                .LessThan(DateTime.Now).WithMessage(ResourceMessagesException.INVALID_DATING_DATE);
            RuleFor(dedication => dedication.VideoLink).NotEmpty().WithMessage(ResourceMessagesException.VIDEO_LINK_EMPTY)
                .Must(BeValidVideoLink).WithMessage(ResourceMessagesException.INVALID_VIDEO_LINK);
        }

        private static bool BeValidVideoLink(string videoLink)
        {
            if (string.IsNullOrWhiteSpace(videoLink))
                return false;

            var youtubeRegex = VideoLinkRegex();

            return youtubeRegex.IsMatch(videoLink);
        }

        [GeneratedRegex(@"^(https?\:\/\/)?(www\.youtube\.com|youtu\.be)\/(watch\?v=)?[a-zA-Z0-9_-]{11}(\S*)?$", RegexOptions.IgnoreCase, "pt-BR")]
        private static partial Regex VideoLinkRegex();
    }
}
