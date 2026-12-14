using System;
using ZeldaGame.GameScripts.Interfaces;

namespace ZeldaGame.GameScripts.Commands;

public sealed class ConditionalCommand : ICommand
{
    private readonly Func<bool> condition;
    private readonly ICommand command;

    public ConditionalCommand(Func<bool> condition, ICommand command)
    {
        this.condition = condition ?? throw new ArgumentNullException(nameof(condition));
        this.command = command ?? throw new ArgumentNullException(nameof(command));
    }

    public void Execute()
    {
        if (condition())
        {
            command.Execute();
        }
    }
}
