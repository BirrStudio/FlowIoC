using System;
using System.Collections.Generic;
using FlowIoC.BaseModule.Bind.Bindings;
using FlowIoC.BaseModule.Contexts;
using FlowIoC.BaseModule.Signals;
using FlowIoC.ConsoleModule;

namespace FlowIoC.BaseModule.Controller.Binders
{
    public class CommandBinding : Binding, ICommandBinding
    {
        public IContext Context { get; protected set; }
        private List<CommandStepVO> _steps = new ();

        /// <summary>
        /// Where this binding was declared - the Bind line in the Context. Carried so a signal
        /// dispatched from inside the sequence can point at the sequence rather than at whatever
        /// started the chain. What the compiler wrote into the call, so it costs nothing.
        /// </summary>
        internal string DeclarationFile { get; private set; }

        internal int DeclarationLine { get; private set; }

        internal void SetDeclaration(string file, int line)
        {
            DeclarationFile = file;
            DeclarationLine = line;
        }

        internal void SetContext(IContext context)
        {
            if (context == null)
                throw new ArgumentNullException(nameof(context), "Context cannot be null.");

            Context = context;
        }

        public ICommandBinding ToSequence<T>() where T : CommandBody, new()
        {
            _steps.Add(new CommandStepVO
            {
                CommandType = typeof(T),
                ExecutionType = CommandExecutionType.Sequence
            });
            return this;
        }

        public ICommandBinding ToSequence<T>(params object[] parameters) where T : CommandBody, new()
        {
            ReportArgumentsToPlainCommand(typeof(T), parameters);
            _steps.Add(new CommandStepVO
            {
                CommandType = typeof(T),
                ExecutionType = CommandExecutionType.Sequence,
                CommandParameters = parameters
            });
            return this;
        }

        /// <inheritdoc cref="ICommandBinding.ToSequence(System.Type, object[])"/>
        public ICommandBinding ToSequence(Type commandType, params object[] parameters)
        {
            if (commandType == null || !typeof(CommandBody).IsAssignableFrom(commandType) || commandType.IsAbstract)
                throw new ArgumentException(
                    "ToSequence needs a concrete Command type; '" + (commandType == null ? "null" : commandType.FullName) + "' is not one.",
                    nameof(commandType));

            ReportArgumentsToPlainCommand(commandType, parameters);
            _steps.Add(new CommandStepVO
            {
                CommandType = commandType,
                ExecutionType = CommandExecutionType.Sequence,
                CommandParameters = parameters != null && parameters.Length > 0 ? parameters : null
            });
            return this;
        }

        public ICommandBinding ToParallel<T>() where T : CommandBody, new()
        {
            _steps.Add(new CommandStepVO
            {
                CommandType = typeof(T),
                ExecutionType = CommandExecutionType.Parallel
            });
            return this;
        }

        public ICommandBinding ToParallel<T>(params object[] parameters) where T : CommandBody, new()
        {
            ReportArgumentsToPlainCommand(typeof(T), parameters);
            _steps.Add(new CommandStepVO
            {
                CommandType = typeof(T),
                ExecutionType = CommandExecutionType.Parallel,
                CommandParameters = parameters
            });
            return this;
        }

        public ICommandBinding ToGroupAsSequence(ISignalBody key, params object[] signalParameters)
        {
            var step = new CommandStepVO
            {
                CommandType = null,
                ExecutionType = CommandExecutionType.Sequence,
                GroupKey = key,
                SignalParameters = signalParameters
            };
            _steps.Add(step);
            return this;
        }
        
        public ICommandBinding ToGroupAsParallel(ISignalBody key, params object[] signalParameters)
        {
            var step = new CommandStepVO
            {
                CommandType = null,
                ExecutionType = CommandExecutionType.Parallel,
                GroupKey = key,
                SignalParameters = signalParameters
            };
            _steps.Add(step);
            return this;
        }
        /// <summary>
        /// A plain Command's Execute takes nothing, so arguments bound to it are dropped and every
        /// [SignalParam] it reads keeps its default - the step looks right and runs wrong. Reported
        /// here, at the bind, from the stack: the frame it opens is the ToSequence or ToParallel
        /// line in the Context. A signal's own payload reaching a plain Command stays legal; only
        /// arguments written into the binding are refused.
        /// </summary>
        private void ReportArgumentsToPlainCommand(Type commandType, object[] parameters)
        {
            if (parameters == null || parameters.Length == 0 || !typeof(Command).IsAssignableFrom(commandType))
                return;

            string signal = Key is ISignalBody body ? body.Name : "its signal";

            FlowLogger.LogError(SystemLogType.CommandOperation,
                "<b><color=#FF6666>► Arguments bound to a Command that takes none!</color></b>\n" +
                "<b><color=#FF6666>► Command:</color><color=#FFEFD5> " + commandType.Name + "</color></b>\n" +
                "<b><color=#FF6666>► Binding:</color><color=#FFEFD5> " + signal + ", " + parameters.Length + " argument(s)</color></b>\n" +
                "<b><color=#FF6666>► Fix:</color><color=#FFEFD5> derive it from Command<T> and take the value in Execute, or drop the arguments</color></b>",
                commandType.Name + " is bound to " + signal + " with " + parameters.Length +
                " argument(s), but it derives from Command, whose Execute takes none: the arguments never arrive " +
                "and a [SignalParam] reading them keeps its default. Derive it from Command<T> and take the value in Execute, or drop the arguments.");
        }

        public List<CommandStepVO> GetCommandSteps()
        {
            return _steps;
        }
        public override void Clear()
        {
            Context = null;
            _steps.Clear();
            base.Clear();
        }
    }
}