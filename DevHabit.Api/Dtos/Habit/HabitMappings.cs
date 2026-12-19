using DevHabit.Api.Entities;
using DevHabit.Api.Enums;
using DevHabit.Api.Services;


namespace DevHabit.Api.Dtos.Habit;

internal static class HabitMappings
{

    public static readonly SortMappingDefinition<HabitDto, Entities.Habit> SortMapping = new()
    {
        Mappings =
        [
            new SortMapping(nameof(HabitDto.Name), nameof(Entities.Habit.Name)),
            new SortMapping(nameof(HabitDto.Description), nameof(Entities.Habit.Description)),
            new SortMapping(nameof(HabitDto.Type), nameof(Entities.Habit.Type)),

            new SortMapping(
                $"{nameof(HabitDto.Frequency)}.{nameof(FrequencyDto.FrequencyType)}",
                $"{nameof(Entities.Habit.Frequency)}.{nameof(Frequency.FrequencyType)}"),

            new SortMapping(
                $"{nameof(HabitDto.Frequency)}.{nameof(FrequencyDto.TimePerPeriod)}",
                $"{nameof(Entities.Habit.Frequency)}.{nameof(Frequency.TimePerPeriod)}"),

            new SortMapping(
                $"{nameof(HabitDto.Target)}.{nameof(TargetDto.Value)}",
                $"{nameof(Entities.Habit.Target)}.{nameof(Target.Value)}"),

            new SortMapping(
                $"{nameof(HabitDto.Target)}.{nameof(TargetDto.Unit)}",
                $"{nameof(Entities.Habit.Target)}.{nameof(Target.Unit)}"),

            new SortMapping(nameof(HabitDto.Status), nameof(Entities.Habit.Status)),
            new SortMapping(nameof(HabitDto.EndDate), nameof(Entities.Habit.EndDate)),
            new SortMapping(nameof(HabitDto.CreatedAtUtc), nameof(Entities.Habit.CreatedAtUtc)),
            new SortMapping(nameof(HabitDto.UpdatedAtUtc), nameof(Entities.Habit.UpdatedAtUtc)),
            new SortMapping(nameof(HabitDto.LastCompletedAtUtc), nameof(Entities.Habit.LastCompletedAtUtc))
        ]
    };
    
    
    

    public static HabitDto ToDto(this Entities.Habit habit)
    =>  new HabitDto()
     {
       Id = habit.Id,
       Name = habit.Name,
       Description = habit.Description,
       Type = habit.Type,
       Frequency = new FrequencyDto()
       {
           FrequencyType = habit.Frequency.FrequencyType,
           TimePerPeriod = habit.Frequency.TimePerPeriod,
       },
       Target = new TargetDto()
       {
           Unit = habit.Target.Unit,
           Value = habit.Target.Value,
       },
       Status = habit.Status,
       IsArchived = habit.IsArchived,
       EndDate = habit.EndDate,
       MileStone = habit.MileStone == null
           ? null
           : new MileStoneDto()
           {
               Current = habit.MileStone.Current,
               Target = habit.MileStone.Target,
           },
       CreatedAtUtc = habit.CreatedAtUtc,
       UpdatedAtUtc = habit.UpdatedAtUtc,
       LastCompletedAtUtc = habit.LastCompletedAtUtc,
    };


    public static Entities.Habit ToEntity(this CreateHabitDto dto)
    {
        Entities.Habit habit = new()
        {
            Id = $"h_{Guid.CreateVersion7()}",
            Name=dto.Name,
            Description=dto.Description,
            Type=dto.Type,
            Frequency=new Frequency()
            {
                FrequencyType =  dto.Frequency.FrequencyType,
                TimePerPeriod =  dto.Frequency.TimePerPeriod,
            },
            Target = new  Target()
            {
                Unit =   dto.Target.Unit,
                Value =    dto.Target.Value,
            },
            Status=HabitStatus.Ongoing,
            IsArchived = false,
            EndDate = dto.EndDate,
            MileStone = dto.MileStone is not null ? new MileStone()
            {
                Current =  0,
                Target =   dto.MileStone.Target,
            }: null,
            CreatedAtUtc = DateTime.UtcNow,
        };

        return habit;
    }


    public static void updateFromDto(this Entities.Habit habit, UpdateHabitDto dto)
    {
        habit.Name = dto.Name;
        habit.Description = dto.Description;
        habit.Type = dto.Type;
        habit.Frequency = new Frequency()
        {
            FrequencyType = dto.Frequency.FrequencyType,
            TimePerPeriod = dto.Frequency.TimePerPeriod,
        };
        habit.Target = new Target()
        {
            Unit =  dto.Target.Unit,
            Value = dto.Target.Value,
        };

        if (dto.MileStone != null)
        {
            habit.MileStone ??= new MileStone();
            habit.MileStone.Target = dto.MileStone.Target;
        }
        
        habit.UpdatedAtUtc = DateTime.UtcNow;

    }


}
