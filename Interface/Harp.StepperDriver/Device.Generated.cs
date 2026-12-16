using Bonsai;
using Bonsai.Harp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reactive.Linq;
using System.Xml.Serialization;

namespace Harp.StepperDriver
{
    /// <summary>
    /// Generates events and processes commands for the StepperDriver device connected
    /// at the specified serial port.
    /// </summary>
    [Combinator(MethodName = nameof(Generate))]
    [WorkflowElementCategory(ElementCategory.Source)]
    [Description("Generates events and processes commands for the StepperDriver device.")]
    public partial class Device : Bonsai.Harp.Device, INamedElement
    {
        /// <summary>
        /// Represents the unique identity class of the <see cref="StepperDriver"/> device.
        /// This field is constant.
        /// </summary>
        public const int WhoAmI = 1130;

        /// <summary>
        /// Initializes a new instance of the <see cref="Device"/> class.
        /// </summary>
        public Device() : base(WhoAmI) { }

        string INamedElement.Name => nameof(StepperDriver);

        /// <summary>
        /// Gets a read-only mapping from address to register type.
        /// </summary>
        public static new IReadOnlyDictionary<int, Type> RegisterMap { get; } = new Dictionary<int, Type>
            (Bonsai.Harp.Device.RegisterMap.ToDictionary(entry => entry.Key, entry => entry.Value))
        {
            { 32, typeof(EnableDriver) },
            { 33, typeof(DisableDriver) },
            { 34, typeof(EnableEncoders) },
            { 35, typeof(DisableEncoders) },
            { 36, typeof(EnableDigitalInputs) },
            { 37, typeof(DisableDigitalInputs) },
            { 38, typeof(Motor0OperationMode) },
            { 39, typeof(Motor1OperationMode) },
            { 40, typeof(Motor2OperationMode) },
            { 41, typeof(Motor3OperationMode) },
            { 42, typeof(Motor0MicrostepResolution) },
            { 43, typeof(Motor1MicrostepResolution) },
            { 44, typeof(Motor2MicrostepResolution) },
            { 45, typeof(Motor3MicrostepResolution) },
            { 46, typeof(Motor0MaximumRunCurrent) },
            { 47, typeof(Motor1MaximumRunCurrent) },
            { 48, typeof(Motor2MaximumRunCurrent) },
            { 49, typeof(Motor3MaximumRunCurrent) },
            { 50, typeof(Motor0HoldCurrentReduction) },
            { 51, typeof(Motor1HoldCurrentReduction) },
            { 52, typeof(Motor2HoldCurrentReduction) },
            { 53, typeof(Motor3HoldCurrentReduction) },
            { 54, typeof(Motor0StepInterval) },
            { 55, typeof(Motor1StepInterval) },
            { 56, typeof(Motor2StepInterval) },
            { 57, typeof(Motor3StepInterval) },
            { 58, typeof(Motor0MaximumStepInterval) },
            { 59, typeof(Motor1MaximumStepInterval) },
            { 60, typeof(Motor2MaximumStepInterval) },
            { 61, typeof(Motor3MaximumStepInterval) },
            { 62, typeof(Motor0StepAccelerationInterval) },
            { 63, typeof(Motor1StepAccelerationInterval) },
            { 64, typeof(Motor2StepAccelerationInterval) },
            { 65, typeof(Motor3StepAccelerationInterval) },
            { 66, typeof(EncoderMode) },
            { 67, typeof(EncoderSamplingRate) },
            { 68, typeof(Input0OpMode) },
            { 69, typeof(Input1OpMode) },
            { 70, typeof(Input2OpMode) },
            { 71, typeof(Input3OpMode) },
            { 72, typeof(InterlockEnabled) },
            { 73, typeof(AccumulatedStepsSamplingRate) },
            { 74, typeof(MotorStopped) },
            { 75, typeof(MotorOverVoltageDetection) },
            { 76, typeof(MotorRaisedError) },
            { 77, typeof(Encoders) },
            { 78, typeof(DigitalInputState) },
            { 79, typeof(DeviceState) },
            { 80, typeof(MoveRelative) },
            { 81, typeof(Motor0MoveRelative) },
            { 82, typeof(Motor1MoveRelative) },
            { 83, typeof(Motor2MoveRelative) },
            { 84, typeof(Motor3MoveRelative) },
            { 85, typeof(MoveAbsolute) },
            { 86, typeof(Motor0MoveAbsolute) },
            { 87, typeof(Motor1MoveAbsolute) },
            { 88, typeof(Motor2MoveAbsolute) },
            { 89, typeof(Motor3MoveAbsolute) },
            { 90, typeof(AccumulatedSteps) },
            { 91, typeof(Motor0AccumulatedSteps) },
            { 92, typeof(Motor1AccumulatedSteps) },
            { 93, typeof(Motor2AccumulatedSteps) },
            { 94, typeof(Motor3AccumulatedSteps) },
            { 95, typeof(MaxPosition) },
            { 96, typeof(Motor0MaxPosition) },
            { 97, typeof(Motor1MaxPosition) },
            { 98, typeof(Motor2MaxPosition) },
            { 99, typeof(Motor3MaxPosition) },
            { 100, typeof(MinPosition) },
            { 101, typeof(Motor0MinPosition) },
            { 102, typeof(Motor1MinPosition) },
            { 103, typeof(Motor2MinPosition) },
            { 104, typeof(Motor3MinPosition) },
            { 105, typeof(StepRelative) },
            { 106, typeof(Motor0StepRelative) },
            { 107, typeof(Motor1StepRelative) },
            { 108, typeof(Motor2StepRelative) },
            { 109, typeof(Motor3StepRelative) },
            { 110, typeof(StopMotors) },
            { 111, typeof(ResetMotors) },
            { 112, typeof(ResetEncoders) },
            { 113, typeof(Reserved0) },
            { 114, typeof(Reserved1) },
            { 115, typeof(Reserved2) },
            { 116, typeof(Reserved3) },
            { 117, typeof(Reserved4) },
            { 118, typeof(Reserved5) },
            { 119, typeof(Reserved6) },
            { 120, typeof(Reserved7) },
            { 121, typeof(Reserved8) },
            { 122, typeof(Reserved9) },
            { 123, typeof(Reserved10) },
            { 124, typeof(Reserved11) },
            { 125, typeof(Reserved12) },
            { 126, typeof(Reserved13) },
            { 127, typeof(Reserved14) },
            { 128, typeof(Reserved15) },
            { 129, typeof(Reserved16) },
            { 130, typeof(TriggerQuickMovement) },
            { 131, typeof(Motor1QuickMovementPulseDistance) },
            { 132, typeof(Motor2QuickMovementPulseDistance) },
            { 133, typeof(Motor1QuickMovementNominalSpeed) },
            { 134, typeof(Motor2QuickMovementNominalSpeed) },
            { 135, typeof(Motor1QuickMovementInitialSpeed) },
            { 136, typeof(Motor2QuickMovementInitialSpeed) },
            { 137, typeof(Motor1QuickMovementAcceleration) },
            { 138, typeof(Motor2QuickMovementAcceleration) },
            { 139, typeof(Motor1QuickMovementDistance) },
            { 140, typeof(Motor2QuickMovementDistance) },
            { 141, typeof(Motor0Acceleration) },
            { 142, typeof(Motor1Acceleration) },
            { 143, typeof(Motor2Acceleration) },
            { 144, typeof(Motor3Acceleration) },
            { 145, typeof(HomeMotors) },
            { 146, typeof(HomingState) },
            { 147, typeof(HomingConfig) },
            { 148, typeof(HomingStepInterval) },
            { 149, typeof(HomingSlowStepInterval) },
            { 150, typeof(HomingSearchDistance) },
            { 151, typeof(HomingBackoff) }
        };

        /// <summary>
        /// Gets the contents of the metadata file describing the <see cref="StepperDriver"/>
        /// device registers.
        /// </summary>
        public static readonly string Metadata = GetDeviceMetadata();

        static string GetDeviceMetadata()
        {
            var deviceType = typeof(Device);
            using var metadataStream = deviceType.Assembly.GetManifestResourceStream($"{deviceType.Namespace}.device.yml");
            using var streamReader = new System.IO.StreamReader(metadataStream);
            return streamReader.ReadToEnd();
        }
    }

    /// <summary>
    /// Represents an operator that returns the contents of the metadata file
    /// describing the <see cref="StepperDriver"/> device registers.
    /// </summary>
    [Description("Returns the contents of the metadata file describing the StepperDriver device registers.")]
    public partial class GetDeviceMetadata : Source<string>
    {
        /// <summary>
        /// Returns an observable sequence with the contents of the metadata file
        /// describing the <see cref="StepperDriver"/> device registers.
        /// </summary>
        /// <returns>
        /// A sequence with a single <see cref="string"/> object representing the
        /// contents of the metadata file.
        /// </returns>
        public override IObservable<string> Generate()
        {
            return Observable.Return(Device.Metadata);
        }
    }

    /// <summary>
    /// Represents an operator that groups the sequence of <see cref="StepperDriver"/>" messages by register type.
    /// </summary>
    [Description("Groups the sequence of StepperDriver messages by register type.")]
    public partial class GroupByRegister : Combinator<HarpMessage, IGroupedObservable<Type, HarpMessage>>
    {
        /// <summary>
        /// Groups an observable sequence of <see cref="StepperDriver"/> messages
        /// by register type.
        /// </summary>
        /// <param name="source">The sequence of Harp device messages.</param>
        /// <returns>
        /// A sequence of observable groups, each of which corresponds to a unique
        /// <see cref="StepperDriver"/> register.
        /// </returns>
        public override IObservable<IGroupedObservable<Type, HarpMessage>> Process(IObservable<HarpMessage> source)
        {
            return source.GroupBy(message => Device.RegisterMap[message.Address]);
        }
    }

    /// <summary>
    /// Represents an operator that writes the sequence of <see cref="StepperDriver"/>" messages
    /// to the standard Harp storage format.
    /// </summary>
    [Description("Writes the sequence of StepperDriver messages to the standard Harp storage format.")]
    public partial class DeviceDataWriter : Sink<HarpMessage>, INamedElement
    {
        const string BinaryExtension = ".bin";
        const string MetadataFileName = "device.yml";
        readonly Bonsai.Harp.MessageWriter writer = new();

        string INamedElement.Name => nameof(StepperDriver) + "DataWriter";

        /// <summary>
        /// Gets or sets the relative or absolute path on which to save the message data.
        /// </summary>
        [Description("The relative or absolute path of the directory on which to save the message data.")]
        [Editor("Bonsai.Design.SaveFileNameEditor, Bonsai.Design", DesignTypes.UITypeEditor)]
        public string Path
        {
            get => System.IO.Path.GetDirectoryName(writer.FileName);
            set => writer.FileName = System.IO.Path.Combine(value, nameof(StepperDriver) + BinaryExtension);
        }

        /// <summary>
        /// Gets or sets a value indicating whether element writing should be buffered. If <see langword="true"/>,
        /// the write commands will be queued in memory as fast as possible and will be processed
        /// by the writer in a different thread. Otherwise, writing will be done in the same
        /// thread in which notifications arrive.
        /// </summary>
        [Description("Indicates whether writing should be buffered.")]
        public bool Buffered
        {
            get => writer.Buffered;
            set => writer.Buffered = value;
        }

        /// <summary>
        /// Gets or sets a value indicating whether to overwrite the output file if it already exists.
        /// </summary>
        [Description("Indicates whether to overwrite the output file if it already exists.")]
        public bool Overwrite
        {
            get => writer.Overwrite;
            set => writer.Overwrite = value;
        }

        /// <summary>
        /// Gets or sets a value specifying how the message filter will use the matching criteria.
        /// </summary>
        [Description("Specifies how the message filter will use the matching criteria.")]
        public FilterType FilterType
        {
            get => writer.FilterType;
            set => writer.FilterType = value;
        }

        /// <summary>
        /// Gets or sets a value specifying the expected message type. If no value is
        /// specified, all messages will be accepted.
        /// </summary>
        [Description("Specifies the expected message type. If no value is specified, all messages will be accepted.")]
        public MessageType? MessageType
        {
            get => writer.MessageType;
            set => writer.MessageType = value;
        }

        private IObservable<TSource> WriteDeviceMetadata<TSource>(IObservable<TSource> source)
        {
            var basePath = Path;
            if (string.IsNullOrEmpty(basePath))
                return source;

            var metadataPath = System.IO.Path.Combine(basePath, MetadataFileName);
            return Observable.Create<TSource>(observer =>
            {
                Bonsai.IO.PathHelper.EnsureDirectory(metadataPath);
                if (System.IO.File.Exists(metadataPath) && !Overwrite)
                {
                    throw new System.IO.IOException(string.Format("The file '{0}' already exists.", metadataPath));
                }

                System.IO.File.WriteAllText(metadataPath, Device.Metadata);
                return source.SubscribeSafe(observer);
            });
        }

        /// <summary>
        /// Writes each Harp message in the sequence to the specified binary file, and the
        /// contents of the device metadata file to a separate text file.
        /// </summary>
        /// <param name="source">The sequence of messages to write to the file.</param>
        /// <returns>
        /// An observable sequence that is identical to the <paramref name="source"/>
        /// sequence but where there is an additional side effect of writing the
        /// messages to a raw binary file, and the contents of the device metadata file
        /// to a separate text file.
        /// </returns>
        public override IObservable<HarpMessage> Process(IObservable<HarpMessage> source)
        {
            return source.Publish(ps => ps.Merge(
                WriteDeviceMetadata(writer.Process(ps.GroupBy(message => message.Address)))
                .IgnoreElements()
                .Cast<HarpMessage>()));
        }

        /// <summary>
        /// Writes each Harp message in the sequence of observable groups to the
        /// corresponding binary file, where the name of each file is generated from
        /// the common group register address. The contents of the device metadata file are
        /// written to a separate text file.
        /// </summary>
        /// <param name="source">
        /// A sequence of observable groups, each of which corresponds to a unique register
        /// address.
        /// </param>
        /// <returns>
        /// An observable sequence that is identical to the <paramref name="source"/>
        /// sequence but where there is an additional side effect of writing the Harp
        /// messages in each group to the corresponding file, and the contents of the device
        /// metadata file to a separate text file.
        /// </returns>
        public IObservable<IGroupedObservable<int, HarpMessage>> Process(IObservable<IGroupedObservable<int, HarpMessage>> source)
        {
            return WriteDeviceMetadata(writer.Process(source));
        }

        /// <summary>
        /// Writes each Harp message in the sequence of observable groups to the
        /// corresponding binary file, where the name of each file is generated from
        /// the common group register name. The contents of the device metadata file are
        /// written to a separate text file.
        /// </summary>
        /// <param name="source">
        /// A sequence of observable groups, each of which corresponds to a unique register
        /// type.
        /// </param>
        /// <returns>
        /// An observable sequence that is identical to the <paramref name="source"/>
        /// sequence but where there is an additional side effect of writing the Harp
        /// messages in each group to the corresponding file, and the contents of the device
        /// metadata file to a separate text file.
        /// </returns>
        public IObservable<IGroupedObservable<Type, HarpMessage>> Process(IObservable<IGroupedObservable<Type, HarpMessage>> source)
        {
            return WriteDeviceMetadata(writer.Process(source));
        }
    }

    /// <summary>
    /// Represents an operator that filters register-specific messages
    /// reported by the <see cref="StepperDriver"/> device.
    /// </summary>
    /// <seealso cref="EnableDriver"/>
    /// <seealso cref="DisableDriver"/>
    /// <seealso cref="EnableEncoders"/>
    /// <seealso cref="DisableEncoders"/>
    /// <seealso cref="EnableDigitalInputs"/>
    /// <seealso cref="DisableDigitalInputs"/>
    /// <seealso cref="Motor0OperationMode"/>
    /// <seealso cref="Motor1OperationMode"/>
    /// <seealso cref="Motor2OperationMode"/>
    /// <seealso cref="Motor3OperationMode"/>
    /// <seealso cref="Motor0MicrostepResolution"/>
    /// <seealso cref="Motor1MicrostepResolution"/>
    /// <seealso cref="Motor2MicrostepResolution"/>
    /// <seealso cref="Motor3MicrostepResolution"/>
    /// <seealso cref="Motor0MaximumRunCurrent"/>
    /// <seealso cref="Motor1MaximumRunCurrent"/>
    /// <seealso cref="Motor2MaximumRunCurrent"/>
    /// <seealso cref="Motor3MaximumRunCurrent"/>
    /// <seealso cref="Motor0HoldCurrentReduction"/>
    /// <seealso cref="Motor1HoldCurrentReduction"/>
    /// <seealso cref="Motor2HoldCurrentReduction"/>
    /// <seealso cref="Motor3HoldCurrentReduction"/>
    /// <seealso cref="Motor0StepInterval"/>
    /// <seealso cref="Motor1StepInterval"/>
    /// <seealso cref="Motor2StepInterval"/>
    /// <seealso cref="Motor3StepInterval"/>
    /// <seealso cref="Motor0MaximumStepInterval"/>
    /// <seealso cref="Motor1MaximumStepInterval"/>
    /// <seealso cref="Motor2MaximumStepInterval"/>
    /// <seealso cref="Motor3MaximumStepInterval"/>
    /// <seealso cref="Motor0StepAccelerationInterval"/>
    /// <seealso cref="Motor1StepAccelerationInterval"/>
    /// <seealso cref="Motor2StepAccelerationInterval"/>
    /// <seealso cref="Motor3StepAccelerationInterval"/>
    /// <seealso cref="EncoderMode"/>
    /// <seealso cref="EncoderSamplingRate"/>
    /// <seealso cref="Input0OpMode"/>
    /// <seealso cref="Input1OpMode"/>
    /// <seealso cref="Input2OpMode"/>
    /// <seealso cref="Input3OpMode"/>
    /// <seealso cref="InterlockEnabled"/>
    /// <seealso cref="AccumulatedStepsSamplingRate"/>
    /// <seealso cref="MotorStopped"/>
    /// <seealso cref="MotorOverVoltageDetection"/>
    /// <seealso cref="MotorRaisedError"/>
    /// <seealso cref="Encoders"/>
    /// <seealso cref="DigitalInputState"/>
    /// <seealso cref="DeviceState"/>
    /// <seealso cref="MoveRelative"/>
    /// <seealso cref="Motor0MoveRelative"/>
    /// <seealso cref="Motor1MoveRelative"/>
    /// <seealso cref="Motor2MoveRelative"/>
    /// <seealso cref="Motor3MoveRelative"/>
    /// <seealso cref="MoveAbsolute"/>
    /// <seealso cref="Motor0MoveAbsolute"/>
    /// <seealso cref="Motor1MoveAbsolute"/>
    /// <seealso cref="Motor2MoveAbsolute"/>
    /// <seealso cref="Motor3MoveAbsolute"/>
    /// <seealso cref="AccumulatedSteps"/>
    /// <seealso cref="Motor0AccumulatedSteps"/>
    /// <seealso cref="Motor1AccumulatedSteps"/>
    /// <seealso cref="Motor2AccumulatedSteps"/>
    /// <seealso cref="Motor3AccumulatedSteps"/>
    /// <seealso cref="MaxPosition"/>
    /// <seealso cref="Motor0MaxPosition"/>
    /// <seealso cref="Motor1MaxPosition"/>
    /// <seealso cref="Motor2MaxPosition"/>
    /// <seealso cref="Motor3MaxPosition"/>
    /// <seealso cref="MinPosition"/>
    /// <seealso cref="Motor0MinPosition"/>
    /// <seealso cref="Motor1MinPosition"/>
    /// <seealso cref="Motor2MinPosition"/>
    /// <seealso cref="Motor3MinPosition"/>
    /// <seealso cref="StepRelative"/>
    /// <seealso cref="Motor0StepRelative"/>
    /// <seealso cref="Motor1StepRelative"/>
    /// <seealso cref="Motor2StepRelative"/>
    /// <seealso cref="Motor3StepRelative"/>
    /// <seealso cref="StopMotors"/>
    /// <seealso cref="ResetEncoders"/>
    /// <seealso cref="TriggerQuickMovement"/>
    /// <seealso cref="Motor1QuickMovementPulseDistance"/>
    /// <seealso cref="Motor2QuickMovementPulseDistance"/>
    /// <seealso cref="Motor1QuickMovementNominalSpeed"/>
    /// <seealso cref="Motor2QuickMovementNominalSpeed"/>
    /// <seealso cref="Motor1QuickMovementInitialSpeed"/>
    /// <seealso cref="Motor2QuickMovementInitialSpeed"/>
    /// <seealso cref="Motor1QuickMovementAcceleration"/>
    /// <seealso cref="Motor2QuickMovementAcceleration"/>
    /// <seealso cref="Motor1QuickMovementDistance"/>
    /// <seealso cref="Motor2QuickMovementDistance"/>
    /// <seealso cref="Motor0Acceleration"/>
    /// <seealso cref="Motor1Acceleration"/>
    /// <seealso cref="Motor2Acceleration"/>
    /// <seealso cref="Motor3Acceleration"/>
    /// <seealso cref="HomeMotors"/>
    /// <seealso cref="HomingState"/>
    /// <seealso cref="HomingConfig"/>
    /// <seealso cref="HomingStepInterval"/>
    /// <seealso cref="HomingSlowStepInterval"/>
    /// <seealso cref="HomingSearchDistance"/>
    /// <seealso cref="HomingBackoff"/>
    [XmlInclude(typeof(EnableDriver))]
    [XmlInclude(typeof(DisableDriver))]
    [XmlInclude(typeof(EnableEncoders))]
    [XmlInclude(typeof(DisableEncoders))]
    [XmlInclude(typeof(EnableDigitalInputs))]
    [XmlInclude(typeof(DisableDigitalInputs))]
    [XmlInclude(typeof(Motor0OperationMode))]
    [XmlInclude(typeof(Motor1OperationMode))]
    [XmlInclude(typeof(Motor2OperationMode))]
    [XmlInclude(typeof(Motor3OperationMode))]
    [XmlInclude(typeof(Motor0MicrostepResolution))]
    [XmlInclude(typeof(Motor1MicrostepResolution))]
    [XmlInclude(typeof(Motor2MicrostepResolution))]
    [XmlInclude(typeof(Motor3MicrostepResolution))]
    [XmlInclude(typeof(Motor0MaximumRunCurrent))]
    [XmlInclude(typeof(Motor1MaximumRunCurrent))]
    [XmlInclude(typeof(Motor2MaximumRunCurrent))]
    [XmlInclude(typeof(Motor3MaximumRunCurrent))]
    [XmlInclude(typeof(Motor0HoldCurrentReduction))]
    [XmlInclude(typeof(Motor1HoldCurrentReduction))]
    [XmlInclude(typeof(Motor2HoldCurrentReduction))]
    [XmlInclude(typeof(Motor3HoldCurrentReduction))]
    [XmlInclude(typeof(Motor0StepInterval))]
    [XmlInclude(typeof(Motor1StepInterval))]
    [XmlInclude(typeof(Motor2StepInterval))]
    [XmlInclude(typeof(Motor3StepInterval))]
    [XmlInclude(typeof(Motor0MaximumStepInterval))]
    [XmlInclude(typeof(Motor1MaximumStepInterval))]
    [XmlInclude(typeof(Motor2MaximumStepInterval))]
    [XmlInclude(typeof(Motor3MaximumStepInterval))]
    [XmlInclude(typeof(Motor0StepAccelerationInterval))]
    [XmlInclude(typeof(Motor1StepAccelerationInterval))]
    [XmlInclude(typeof(Motor2StepAccelerationInterval))]
    [XmlInclude(typeof(Motor3StepAccelerationInterval))]
    [XmlInclude(typeof(EncoderMode))]
    [XmlInclude(typeof(EncoderSamplingRate))]
    [XmlInclude(typeof(Input0OpMode))]
    [XmlInclude(typeof(Input1OpMode))]
    [XmlInclude(typeof(Input2OpMode))]
    [XmlInclude(typeof(Input3OpMode))]
    [XmlInclude(typeof(InterlockEnabled))]
    [XmlInclude(typeof(AccumulatedStepsSamplingRate))]
    [XmlInclude(typeof(MotorStopped))]
    [XmlInclude(typeof(MotorOverVoltageDetection))]
    [XmlInclude(typeof(MotorRaisedError))]
    [XmlInclude(typeof(Encoders))]
    [XmlInclude(typeof(DigitalInputState))]
    [XmlInclude(typeof(DeviceState))]
    [XmlInclude(typeof(MoveRelative))]
    [XmlInclude(typeof(Motor0MoveRelative))]
    [XmlInclude(typeof(Motor1MoveRelative))]
    [XmlInclude(typeof(Motor2MoveRelative))]
    [XmlInclude(typeof(Motor3MoveRelative))]
    [XmlInclude(typeof(MoveAbsolute))]
    [XmlInclude(typeof(Motor0MoveAbsolute))]
    [XmlInclude(typeof(Motor1MoveAbsolute))]
    [XmlInclude(typeof(Motor2MoveAbsolute))]
    [XmlInclude(typeof(Motor3MoveAbsolute))]
    [XmlInclude(typeof(AccumulatedSteps))]
    [XmlInclude(typeof(Motor0AccumulatedSteps))]
    [XmlInclude(typeof(Motor1AccumulatedSteps))]
    [XmlInclude(typeof(Motor2AccumulatedSteps))]
    [XmlInclude(typeof(Motor3AccumulatedSteps))]
    [XmlInclude(typeof(MaxPosition))]
    [XmlInclude(typeof(Motor0MaxPosition))]
    [XmlInclude(typeof(Motor1MaxPosition))]
    [XmlInclude(typeof(Motor2MaxPosition))]
    [XmlInclude(typeof(Motor3MaxPosition))]
    [XmlInclude(typeof(MinPosition))]
    [XmlInclude(typeof(Motor0MinPosition))]
    [XmlInclude(typeof(Motor1MinPosition))]
    [XmlInclude(typeof(Motor2MinPosition))]
    [XmlInclude(typeof(Motor3MinPosition))]
    [XmlInclude(typeof(StepRelative))]
    [XmlInclude(typeof(Motor0StepRelative))]
    [XmlInclude(typeof(Motor1StepRelative))]
    [XmlInclude(typeof(Motor2StepRelative))]
    [XmlInclude(typeof(Motor3StepRelative))]
    [XmlInclude(typeof(StopMotors))]
    [XmlInclude(typeof(ResetEncoders))]
    [XmlInclude(typeof(TriggerQuickMovement))]
    [XmlInclude(typeof(Motor1QuickMovementPulseDistance))]
    [XmlInclude(typeof(Motor2QuickMovementPulseDistance))]
    [XmlInclude(typeof(Motor1QuickMovementNominalSpeed))]
    [XmlInclude(typeof(Motor2QuickMovementNominalSpeed))]
    [XmlInclude(typeof(Motor1QuickMovementInitialSpeed))]
    [XmlInclude(typeof(Motor2QuickMovementInitialSpeed))]
    [XmlInclude(typeof(Motor1QuickMovementAcceleration))]
    [XmlInclude(typeof(Motor2QuickMovementAcceleration))]
    [XmlInclude(typeof(Motor1QuickMovementDistance))]
    [XmlInclude(typeof(Motor2QuickMovementDistance))]
    [XmlInclude(typeof(Motor0Acceleration))]
    [XmlInclude(typeof(Motor1Acceleration))]
    [XmlInclude(typeof(Motor2Acceleration))]
    [XmlInclude(typeof(Motor3Acceleration))]
    [XmlInclude(typeof(HomeMotors))]
    [XmlInclude(typeof(HomingState))]
    [XmlInclude(typeof(HomingConfig))]
    [XmlInclude(typeof(HomingStepInterval))]
    [XmlInclude(typeof(HomingSlowStepInterval))]
    [XmlInclude(typeof(HomingSearchDistance))]
    [XmlInclude(typeof(HomingBackoff))]
    [Description("Filters register-specific messages reported by the StepperDriver device.")]
    public class FilterRegister : FilterRegisterBuilder, INamedElement
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="FilterRegister"/> class.
        /// </summary>
        public FilterRegister()
        {
            Register = new EnableDriver();
        }

        string INamedElement.Name
        {
            get => $"{nameof(StepperDriver)}.{GetElementDisplayName(Register)}";
        }
    }

    /// <summary>
    /// Represents an operator which filters and selects specific messages
    /// reported by the StepperDriver device.
    /// </summary>
    /// <seealso cref="EnableDriver"/>
    /// <seealso cref="DisableDriver"/>
    /// <seealso cref="EnableEncoders"/>
    /// <seealso cref="DisableEncoders"/>
    /// <seealso cref="EnableDigitalInputs"/>
    /// <seealso cref="DisableDigitalInputs"/>
    /// <seealso cref="Motor0OperationMode"/>
    /// <seealso cref="Motor1OperationMode"/>
    /// <seealso cref="Motor2OperationMode"/>
    /// <seealso cref="Motor3OperationMode"/>
    /// <seealso cref="Motor0MicrostepResolution"/>
    /// <seealso cref="Motor1MicrostepResolution"/>
    /// <seealso cref="Motor2MicrostepResolution"/>
    /// <seealso cref="Motor3MicrostepResolution"/>
    /// <seealso cref="Motor0MaximumRunCurrent"/>
    /// <seealso cref="Motor1MaximumRunCurrent"/>
    /// <seealso cref="Motor2MaximumRunCurrent"/>
    /// <seealso cref="Motor3MaximumRunCurrent"/>
    /// <seealso cref="Motor0HoldCurrentReduction"/>
    /// <seealso cref="Motor1HoldCurrentReduction"/>
    /// <seealso cref="Motor2HoldCurrentReduction"/>
    /// <seealso cref="Motor3HoldCurrentReduction"/>
    /// <seealso cref="Motor0StepInterval"/>
    /// <seealso cref="Motor1StepInterval"/>
    /// <seealso cref="Motor2StepInterval"/>
    /// <seealso cref="Motor3StepInterval"/>
    /// <seealso cref="Motor0MaximumStepInterval"/>
    /// <seealso cref="Motor1MaximumStepInterval"/>
    /// <seealso cref="Motor2MaximumStepInterval"/>
    /// <seealso cref="Motor3MaximumStepInterval"/>
    /// <seealso cref="Motor0StepAccelerationInterval"/>
    /// <seealso cref="Motor1StepAccelerationInterval"/>
    /// <seealso cref="Motor2StepAccelerationInterval"/>
    /// <seealso cref="Motor3StepAccelerationInterval"/>
    /// <seealso cref="EncoderMode"/>
    /// <seealso cref="EncoderSamplingRate"/>
    /// <seealso cref="Input0OpMode"/>
    /// <seealso cref="Input1OpMode"/>
    /// <seealso cref="Input2OpMode"/>
    /// <seealso cref="Input3OpMode"/>
    /// <seealso cref="InterlockEnabled"/>
    /// <seealso cref="AccumulatedStepsSamplingRate"/>
    /// <seealso cref="MotorStopped"/>
    /// <seealso cref="MotorOverVoltageDetection"/>
    /// <seealso cref="MotorRaisedError"/>
    /// <seealso cref="Encoders"/>
    /// <seealso cref="DigitalInputState"/>
    /// <seealso cref="DeviceState"/>
    /// <seealso cref="MoveRelative"/>
    /// <seealso cref="Motor0MoveRelative"/>
    /// <seealso cref="Motor1MoveRelative"/>
    /// <seealso cref="Motor2MoveRelative"/>
    /// <seealso cref="Motor3MoveRelative"/>
    /// <seealso cref="MoveAbsolute"/>
    /// <seealso cref="Motor0MoveAbsolute"/>
    /// <seealso cref="Motor1MoveAbsolute"/>
    /// <seealso cref="Motor2MoveAbsolute"/>
    /// <seealso cref="Motor3MoveAbsolute"/>
    /// <seealso cref="AccumulatedSteps"/>
    /// <seealso cref="Motor0AccumulatedSteps"/>
    /// <seealso cref="Motor1AccumulatedSteps"/>
    /// <seealso cref="Motor2AccumulatedSteps"/>
    /// <seealso cref="Motor3AccumulatedSteps"/>
    /// <seealso cref="MaxPosition"/>
    /// <seealso cref="Motor0MaxPosition"/>
    /// <seealso cref="Motor1MaxPosition"/>
    /// <seealso cref="Motor2MaxPosition"/>
    /// <seealso cref="Motor3MaxPosition"/>
    /// <seealso cref="MinPosition"/>
    /// <seealso cref="Motor0MinPosition"/>
    /// <seealso cref="Motor1MinPosition"/>
    /// <seealso cref="Motor2MinPosition"/>
    /// <seealso cref="Motor3MinPosition"/>
    /// <seealso cref="StepRelative"/>
    /// <seealso cref="Motor0StepRelative"/>
    /// <seealso cref="Motor1StepRelative"/>
    /// <seealso cref="Motor2StepRelative"/>
    /// <seealso cref="Motor3StepRelative"/>
    /// <seealso cref="StopMotors"/>
    /// <seealso cref="ResetEncoders"/>
    /// <seealso cref="TriggerQuickMovement"/>
    /// <seealso cref="Motor1QuickMovementPulseDistance"/>
    /// <seealso cref="Motor2QuickMovementPulseDistance"/>
    /// <seealso cref="Motor1QuickMovementNominalSpeed"/>
    /// <seealso cref="Motor2QuickMovementNominalSpeed"/>
    /// <seealso cref="Motor1QuickMovementInitialSpeed"/>
    /// <seealso cref="Motor2QuickMovementInitialSpeed"/>
    /// <seealso cref="Motor1QuickMovementAcceleration"/>
    /// <seealso cref="Motor2QuickMovementAcceleration"/>
    /// <seealso cref="Motor1QuickMovementDistance"/>
    /// <seealso cref="Motor2QuickMovementDistance"/>
    /// <seealso cref="Motor0Acceleration"/>
    /// <seealso cref="Motor1Acceleration"/>
    /// <seealso cref="Motor2Acceleration"/>
    /// <seealso cref="Motor3Acceleration"/>
    /// <seealso cref="HomeMotors"/>
    /// <seealso cref="HomingState"/>
    /// <seealso cref="HomingConfig"/>
    /// <seealso cref="HomingStepInterval"/>
    /// <seealso cref="HomingSlowStepInterval"/>
    /// <seealso cref="HomingSearchDistance"/>
    /// <seealso cref="HomingBackoff"/>
    [XmlInclude(typeof(EnableDriver))]
    [XmlInclude(typeof(DisableDriver))]
    [XmlInclude(typeof(EnableEncoders))]
    [XmlInclude(typeof(DisableEncoders))]
    [XmlInclude(typeof(EnableDigitalInputs))]
    [XmlInclude(typeof(DisableDigitalInputs))]
    [XmlInclude(typeof(Motor0OperationMode))]
    [XmlInclude(typeof(Motor1OperationMode))]
    [XmlInclude(typeof(Motor2OperationMode))]
    [XmlInclude(typeof(Motor3OperationMode))]
    [XmlInclude(typeof(Motor0MicrostepResolution))]
    [XmlInclude(typeof(Motor1MicrostepResolution))]
    [XmlInclude(typeof(Motor2MicrostepResolution))]
    [XmlInclude(typeof(Motor3MicrostepResolution))]
    [XmlInclude(typeof(Motor0MaximumRunCurrent))]
    [XmlInclude(typeof(Motor1MaximumRunCurrent))]
    [XmlInclude(typeof(Motor2MaximumRunCurrent))]
    [XmlInclude(typeof(Motor3MaximumRunCurrent))]
    [XmlInclude(typeof(Motor0HoldCurrentReduction))]
    [XmlInclude(typeof(Motor1HoldCurrentReduction))]
    [XmlInclude(typeof(Motor2HoldCurrentReduction))]
    [XmlInclude(typeof(Motor3HoldCurrentReduction))]
    [XmlInclude(typeof(Motor0StepInterval))]
    [XmlInclude(typeof(Motor1StepInterval))]
    [XmlInclude(typeof(Motor2StepInterval))]
    [XmlInclude(typeof(Motor3StepInterval))]
    [XmlInclude(typeof(Motor0MaximumStepInterval))]
    [XmlInclude(typeof(Motor1MaximumStepInterval))]
    [XmlInclude(typeof(Motor2MaximumStepInterval))]
    [XmlInclude(typeof(Motor3MaximumStepInterval))]
    [XmlInclude(typeof(Motor0StepAccelerationInterval))]
    [XmlInclude(typeof(Motor1StepAccelerationInterval))]
    [XmlInclude(typeof(Motor2StepAccelerationInterval))]
    [XmlInclude(typeof(Motor3StepAccelerationInterval))]
    [XmlInclude(typeof(EncoderMode))]
    [XmlInclude(typeof(EncoderSamplingRate))]
    [XmlInclude(typeof(Input0OpMode))]
    [XmlInclude(typeof(Input1OpMode))]
    [XmlInclude(typeof(Input2OpMode))]
    [XmlInclude(typeof(Input3OpMode))]
    [XmlInclude(typeof(InterlockEnabled))]
    [XmlInclude(typeof(AccumulatedStepsSamplingRate))]
    [XmlInclude(typeof(MotorStopped))]
    [XmlInclude(typeof(MotorOverVoltageDetection))]
    [XmlInclude(typeof(MotorRaisedError))]
    [XmlInclude(typeof(Encoders))]
    [XmlInclude(typeof(DigitalInputState))]
    [XmlInclude(typeof(DeviceState))]
    [XmlInclude(typeof(MoveRelative))]
    [XmlInclude(typeof(Motor0MoveRelative))]
    [XmlInclude(typeof(Motor1MoveRelative))]
    [XmlInclude(typeof(Motor2MoveRelative))]
    [XmlInclude(typeof(Motor3MoveRelative))]
    [XmlInclude(typeof(MoveAbsolute))]
    [XmlInclude(typeof(Motor0MoveAbsolute))]
    [XmlInclude(typeof(Motor1MoveAbsolute))]
    [XmlInclude(typeof(Motor2MoveAbsolute))]
    [XmlInclude(typeof(Motor3MoveAbsolute))]
    [XmlInclude(typeof(AccumulatedSteps))]
    [XmlInclude(typeof(Motor0AccumulatedSteps))]
    [XmlInclude(typeof(Motor1AccumulatedSteps))]
    [XmlInclude(typeof(Motor2AccumulatedSteps))]
    [XmlInclude(typeof(Motor3AccumulatedSteps))]
    [XmlInclude(typeof(MaxPosition))]
    [XmlInclude(typeof(Motor0MaxPosition))]
    [XmlInclude(typeof(Motor1MaxPosition))]
    [XmlInclude(typeof(Motor2MaxPosition))]
    [XmlInclude(typeof(Motor3MaxPosition))]
    [XmlInclude(typeof(MinPosition))]
    [XmlInclude(typeof(Motor0MinPosition))]
    [XmlInclude(typeof(Motor1MinPosition))]
    [XmlInclude(typeof(Motor2MinPosition))]
    [XmlInclude(typeof(Motor3MinPosition))]
    [XmlInclude(typeof(StepRelative))]
    [XmlInclude(typeof(Motor0StepRelative))]
    [XmlInclude(typeof(Motor1StepRelative))]
    [XmlInclude(typeof(Motor2StepRelative))]
    [XmlInclude(typeof(Motor3StepRelative))]
    [XmlInclude(typeof(StopMotors))]
    [XmlInclude(typeof(ResetEncoders))]
    [XmlInclude(typeof(TriggerQuickMovement))]
    [XmlInclude(typeof(Motor1QuickMovementPulseDistance))]
    [XmlInclude(typeof(Motor2QuickMovementPulseDistance))]
    [XmlInclude(typeof(Motor1QuickMovementNominalSpeed))]
    [XmlInclude(typeof(Motor2QuickMovementNominalSpeed))]
    [XmlInclude(typeof(Motor1QuickMovementInitialSpeed))]
    [XmlInclude(typeof(Motor2QuickMovementInitialSpeed))]
    [XmlInclude(typeof(Motor1QuickMovementAcceleration))]
    [XmlInclude(typeof(Motor2QuickMovementAcceleration))]
    [XmlInclude(typeof(Motor1QuickMovementDistance))]
    [XmlInclude(typeof(Motor2QuickMovementDistance))]
    [XmlInclude(typeof(Motor0Acceleration))]
    [XmlInclude(typeof(Motor1Acceleration))]
    [XmlInclude(typeof(Motor2Acceleration))]
    [XmlInclude(typeof(Motor3Acceleration))]
    [XmlInclude(typeof(HomeMotors))]
    [XmlInclude(typeof(HomingState))]
    [XmlInclude(typeof(HomingConfig))]
    [XmlInclude(typeof(HomingStepInterval))]
    [XmlInclude(typeof(HomingSlowStepInterval))]
    [XmlInclude(typeof(HomingSearchDistance))]
    [XmlInclude(typeof(HomingBackoff))]
    [XmlInclude(typeof(TimestampedEnableDriver))]
    [XmlInclude(typeof(TimestampedDisableDriver))]
    [XmlInclude(typeof(TimestampedEnableEncoders))]
    [XmlInclude(typeof(TimestampedDisableEncoders))]
    [XmlInclude(typeof(TimestampedEnableDigitalInputs))]
    [XmlInclude(typeof(TimestampedDisableDigitalInputs))]
    [XmlInclude(typeof(TimestampedMotor0OperationMode))]
    [XmlInclude(typeof(TimestampedMotor1OperationMode))]
    [XmlInclude(typeof(TimestampedMotor2OperationMode))]
    [XmlInclude(typeof(TimestampedMotor3OperationMode))]
    [XmlInclude(typeof(TimestampedMotor0MicrostepResolution))]
    [XmlInclude(typeof(TimestampedMotor1MicrostepResolution))]
    [XmlInclude(typeof(TimestampedMotor2MicrostepResolution))]
    [XmlInclude(typeof(TimestampedMotor3MicrostepResolution))]
    [XmlInclude(typeof(TimestampedMotor0MaximumRunCurrent))]
    [XmlInclude(typeof(TimestampedMotor1MaximumRunCurrent))]
    [XmlInclude(typeof(TimestampedMotor2MaximumRunCurrent))]
    [XmlInclude(typeof(TimestampedMotor3MaximumRunCurrent))]
    [XmlInclude(typeof(TimestampedMotor0HoldCurrentReduction))]
    [XmlInclude(typeof(TimestampedMotor1HoldCurrentReduction))]
    [XmlInclude(typeof(TimestampedMotor2HoldCurrentReduction))]
    [XmlInclude(typeof(TimestampedMotor3HoldCurrentReduction))]
    [XmlInclude(typeof(TimestampedMotor0StepInterval))]
    [XmlInclude(typeof(TimestampedMotor1StepInterval))]
    [XmlInclude(typeof(TimestampedMotor2StepInterval))]
    [XmlInclude(typeof(TimestampedMotor3StepInterval))]
    [XmlInclude(typeof(TimestampedMotor0MaximumStepInterval))]
    [XmlInclude(typeof(TimestampedMotor1MaximumStepInterval))]
    [XmlInclude(typeof(TimestampedMotor2MaximumStepInterval))]
    [XmlInclude(typeof(TimestampedMotor3MaximumStepInterval))]
    [XmlInclude(typeof(TimestampedMotor0StepAccelerationInterval))]
    [XmlInclude(typeof(TimestampedMotor1StepAccelerationInterval))]
    [XmlInclude(typeof(TimestampedMotor2StepAccelerationInterval))]
    [XmlInclude(typeof(TimestampedMotor3StepAccelerationInterval))]
    [XmlInclude(typeof(TimestampedEncoderMode))]
    [XmlInclude(typeof(TimestampedEncoderSamplingRate))]
    [XmlInclude(typeof(TimestampedInput0OpMode))]
    [XmlInclude(typeof(TimestampedInput1OpMode))]
    [XmlInclude(typeof(TimestampedInput2OpMode))]
    [XmlInclude(typeof(TimestampedInput3OpMode))]
    [XmlInclude(typeof(TimestampedInterlockEnabled))]
    [XmlInclude(typeof(TimestampedAccumulatedStepsSamplingRate))]
    [XmlInclude(typeof(TimestampedMotorStopped))]
    [XmlInclude(typeof(TimestampedMotorOverVoltageDetection))]
    [XmlInclude(typeof(TimestampedMotorRaisedError))]
    [XmlInclude(typeof(TimestampedEncoders))]
    [XmlInclude(typeof(TimestampedDigitalInputState))]
    [XmlInclude(typeof(TimestampedDeviceState))]
    [XmlInclude(typeof(TimestampedMoveRelative))]
    [XmlInclude(typeof(TimestampedMotor0MoveRelative))]
    [XmlInclude(typeof(TimestampedMotor1MoveRelative))]
    [XmlInclude(typeof(TimestampedMotor2MoveRelative))]
    [XmlInclude(typeof(TimestampedMotor3MoveRelative))]
    [XmlInclude(typeof(TimestampedMoveAbsolute))]
    [XmlInclude(typeof(TimestampedMotor0MoveAbsolute))]
    [XmlInclude(typeof(TimestampedMotor1MoveAbsolute))]
    [XmlInclude(typeof(TimestampedMotor2MoveAbsolute))]
    [XmlInclude(typeof(TimestampedMotor3MoveAbsolute))]
    [XmlInclude(typeof(TimestampedAccumulatedSteps))]
    [XmlInclude(typeof(TimestampedMotor0AccumulatedSteps))]
    [XmlInclude(typeof(TimestampedMotor1AccumulatedSteps))]
    [XmlInclude(typeof(TimestampedMotor2AccumulatedSteps))]
    [XmlInclude(typeof(TimestampedMotor3AccumulatedSteps))]
    [XmlInclude(typeof(TimestampedMaxPosition))]
    [XmlInclude(typeof(TimestampedMotor0MaxPosition))]
    [XmlInclude(typeof(TimestampedMotor1MaxPosition))]
    [XmlInclude(typeof(TimestampedMotor2MaxPosition))]
    [XmlInclude(typeof(TimestampedMotor3MaxPosition))]
    [XmlInclude(typeof(TimestampedMinPosition))]
    [XmlInclude(typeof(TimestampedMotor0MinPosition))]
    [XmlInclude(typeof(TimestampedMotor1MinPosition))]
    [XmlInclude(typeof(TimestampedMotor2MinPosition))]
    [XmlInclude(typeof(TimestampedMotor3MinPosition))]
    [XmlInclude(typeof(TimestampedStepRelative))]
    [XmlInclude(typeof(TimestampedMotor0StepRelative))]
    [XmlInclude(typeof(TimestampedMotor1StepRelative))]
    [XmlInclude(typeof(TimestampedMotor2StepRelative))]
    [XmlInclude(typeof(TimestampedMotor3StepRelative))]
    [XmlInclude(typeof(TimestampedStopMotors))]
    [XmlInclude(typeof(TimestampedResetEncoders))]
    [XmlInclude(typeof(TimestampedTriggerQuickMovement))]
    [XmlInclude(typeof(TimestampedMotor1QuickMovementPulseDistance))]
    [XmlInclude(typeof(TimestampedMotor2QuickMovementPulseDistance))]
    [XmlInclude(typeof(TimestampedMotor1QuickMovementNominalSpeed))]
    [XmlInclude(typeof(TimestampedMotor2QuickMovementNominalSpeed))]
    [XmlInclude(typeof(TimestampedMotor1QuickMovementInitialSpeed))]
    [XmlInclude(typeof(TimestampedMotor2QuickMovementInitialSpeed))]
    [XmlInclude(typeof(TimestampedMotor1QuickMovementAcceleration))]
    [XmlInclude(typeof(TimestampedMotor2QuickMovementAcceleration))]
    [XmlInclude(typeof(TimestampedMotor1QuickMovementDistance))]
    [XmlInclude(typeof(TimestampedMotor2QuickMovementDistance))]
    [XmlInclude(typeof(TimestampedMotor0Acceleration))]
    [XmlInclude(typeof(TimestampedMotor1Acceleration))]
    [XmlInclude(typeof(TimestampedMotor2Acceleration))]
    [XmlInclude(typeof(TimestampedMotor3Acceleration))]
    [XmlInclude(typeof(TimestampedHomeMotors))]
    [XmlInclude(typeof(TimestampedHomingState))]
    [XmlInclude(typeof(TimestampedHomingConfig))]
    [XmlInclude(typeof(TimestampedHomingStepInterval))]
    [XmlInclude(typeof(TimestampedHomingSlowStepInterval))]
    [XmlInclude(typeof(TimestampedHomingSearchDistance))]
    [XmlInclude(typeof(TimestampedHomingBackoff))]
    [Description("Filters and selects specific messages reported by the StepperDriver device.")]
    public partial class Parse : ParseBuilder, INamedElement
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Parse"/> class.
        /// </summary>
        public Parse()
        {
            Register = new EnableDriver();
        }

        string INamedElement.Name => $"{nameof(StepperDriver)}.{GetElementDisplayName(Register)}";
    }

    /// <summary>
    /// Represents an operator which formats a sequence of values as specific
    /// StepperDriver register messages.
    /// </summary>
    /// <seealso cref="EnableDriver"/>
    /// <seealso cref="DisableDriver"/>
    /// <seealso cref="EnableEncoders"/>
    /// <seealso cref="DisableEncoders"/>
    /// <seealso cref="EnableDigitalInputs"/>
    /// <seealso cref="DisableDigitalInputs"/>
    /// <seealso cref="Motor0OperationMode"/>
    /// <seealso cref="Motor1OperationMode"/>
    /// <seealso cref="Motor2OperationMode"/>
    /// <seealso cref="Motor3OperationMode"/>
    /// <seealso cref="Motor0MicrostepResolution"/>
    /// <seealso cref="Motor1MicrostepResolution"/>
    /// <seealso cref="Motor2MicrostepResolution"/>
    /// <seealso cref="Motor3MicrostepResolution"/>
    /// <seealso cref="Motor0MaximumRunCurrent"/>
    /// <seealso cref="Motor1MaximumRunCurrent"/>
    /// <seealso cref="Motor2MaximumRunCurrent"/>
    /// <seealso cref="Motor3MaximumRunCurrent"/>
    /// <seealso cref="Motor0HoldCurrentReduction"/>
    /// <seealso cref="Motor1HoldCurrentReduction"/>
    /// <seealso cref="Motor2HoldCurrentReduction"/>
    /// <seealso cref="Motor3HoldCurrentReduction"/>
    /// <seealso cref="Motor0StepInterval"/>
    /// <seealso cref="Motor1StepInterval"/>
    /// <seealso cref="Motor2StepInterval"/>
    /// <seealso cref="Motor3StepInterval"/>
    /// <seealso cref="Motor0MaximumStepInterval"/>
    /// <seealso cref="Motor1MaximumStepInterval"/>
    /// <seealso cref="Motor2MaximumStepInterval"/>
    /// <seealso cref="Motor3MaximumStepInterval"/>
    /// <seealso cref="Motor0StepAccelerationInterval"/>
    /// <seealso cref="Motor1StepAccelerationInterval"/>
    /// <seealso cref="Motor2StepAccelerationInterval"/>
    /// <seealso cref="Motor3StepAccelerationInterval"/>
    /// <seealso cref="EncoderMode"/>
    /// <seealso cref="EncoderSamplingRate"/>
    /// <seealso cref="Input0OpMode"/>
    /// <seealso cref="Input1OpMode"/>
    /// <seealso cref="Input2OpMode"/>
    /// <seealso cref="Input3OpMode"/>
    /// <seealso cref="InterlockEnabled"/>
    /// <seealso cref="AccumulatedStepsSamplingRate"/>
    /// <seealso cref="MotorStopped"/>
    /// <seealso cref="MotorOverVoltageDetection"/>
    /// <seealso cref="MotorRaisedError"/>
    /// <seealso cref="Encoders"/>
    /// <seealso cref="DigitalInputState"/>
    /// <seealso cref="DeviceState"/>
    /// <seealso cref="MoveRelative"/>
    /// <seealso cref="Motor0MoveRelative"/>
    /// <seealso cref="Motor1MoveRelative"/>
    /// <seealso cref="Motor2MoveRelative"/>
    /// <seealso cref="Motor3MoveRelative"/>
    /// <seealso cref="MoveAbsolute"/>
    /// <seealso cref="Motor0MoveAbsolute"/>
    /// <seealso cref="Motor1MoveAbsolute"/>
    /// <seealso cref="Motor2MoveAbsolute"/>
    /// <seealso cref="Motor3MoveAbsolute"/>
    /// <seealso cref="AccumulatedSteps"/>
    /// <seealso cref="Motor0AccumulatedSteps"/>
    /// <seealso cref="Motor1AccumulatedSteps"/>
    /// <seealso cref="Motor2AccumulatedSteps"/>
    /// <seealso cref="Motor3AccumulatedSteps"/>
    /// <seealso cref="MaxPosition"/>
    /// <seealso cref="Motor0MaxPosition"/>
    /// <seealso cref="Motor1MaxPosition"/>
    /// <seealso cref="Motor2MaxPosition"/>
    /// <seealso cref="Motor3MaxPosition"/>
    /// <seealso cref="MinPosition"/>
    /// <seealso cref="Motor0MinPosition"/>
    /// <seealso cref="Motor1MinPosition"/>
    /// <seealso cref="Motor2MinPosition"/>
    /// <seealso cref="Motor3MinPosition"/>
    /// <seealso cref="StepRelative"/>
    /// <seealso cref="Motor0StepRelative"/>
    /// <seealso cref="Motor1StepRelative"/>
    /// <seealso cref="Motor2StepRelative"/>
    /// <seealso cref="Motor3StepRelative"/>
    /// <seealso cref="StopMotors"/>
    /// <seealso cref="ResetEncoders"/>
    /// <seealso cref="TriggerQuickMovement"/>
    /// <seealso cref="Motor1QuickMovementPulseDistance"/>
    /// <seealso cref="Motor2QuickMovementPulseDistance"/>
    /// <seealso cref="Motor1QuickMovementNominalSpeed"/>
    /// <seealso cref="Motor2QuickMovementNominalSpeed"/>
    /// <seealso cref="Motor1QuickMovementInitialSpeed"/>
    /// <seealso cref="Motor2QuickMovementInitialSpeed"/>
    /// <seealso cref="Motor1QuickMovementAcceleration"/>
    /// <seealso cref="Motor2QuickMovementAcceleration"/>
    /// <seealso cref="Motor1QuickMovementDistance"/>
    /// <seealso cref="Motor2QuickMovementDistance"/>
    /// <seealso cref="Motor0Acceleration"/>
    /// <seealso cref="Motor1Acceleration"/>
    /// <seealso cref="Motor2Acceleration"/>
    /// <seealso cref="Motor3Acceleration"/>
    /// <seealso cref="HomeMotors"/>
    /// <seealso cref="HomingState"/>
    /// <seealso cref="HomingConfig"/>
    /// <seealso cref="HomingStepInterval"/>
    /// <seealso cref="HomingSlowStepInterval"/>
    /// <seealso cref="HomingSearchDistance"/>
    /// <seealso cref="HomingBackoff"/>
    [XmlInclude(typeof(EnableDriver))]
    [XmlInclude(typeof(DisableDriver))]
    [XmlInclude(typeof(EnableEncoders))]
    [XmlInclude(typeof(DisableEncoders))]
    [XmlInclude(typeof(EnableDigitalInputs))]
    [XmlInclude(typeof(DisableDigitalInputs))]
    [XmlInclude(typeof(Motor0OperationMode))]
    [XmlInclude(typeof(Motor1OperationMode))]
    [XmlInclude(typeof(Motor2OperationMode))]
    [XmlInclude(typeof(Motor3OperationMode))]
    [XmlInclude(typeof(Motor0MicrostepResolution))]
    [XmlInclude(typeof(Motor1MicrostepResolution))]
    [XmlInclude(typeof(Motor2MicrostepResolution))]
    [XmlInclude(typeof(Motor3MicrostepResolution))]
    [XmlInclude(typeof(Motor0MaximumRunCurrent))]
    [XmlInclude(typeof(Motor1MaximumRunCurrent))]
    [XmlInclude(typeof(Motor2MaximumRunCurrent))]
    [XmlInclude(typeof(Motor3MaximumRunCurrent))]
    [XmlInclude(typeof(Motor0HoldCurrentReduction))]
    [XmlInclude(typeof(Motor1HoldCurrentReduction))]
    [XmlInclude(typeof(Motor2HoldCurrentReduction))]
    [XmlInclude(typeof(Motor3HoldCurrentReduction))]
    [XmlInclude(typeof(Motor0StepInterval))]
    [XmlInclude(typeof(Motor1StepInterval))]
    [XmlInclude(typeof(Motor2StepInterval))]
    [XmlInclude(typeof(Motor3StepInterval))]
    [XmlInclude(typeof(Motor0MaximumStepInterval))]
    [XmlInclude(typeof(Motor1MaximumStepInterval))]
    [XmlInclude(typeof(Motor2MaximumStepInterval))]
    [XmlInclude(typeof(Motor3MaximumStepInterval))]
    [XmlInclude(typeof(Motor0StepAccelerationInterval))]
    [XmlInclude(typeof(Motor1StepAccelerationInterval))]
    [XmlInclude(typeof(Motor2StepAccelerationInterval))]
    [XmlInclude(typeof(Motor3StepAccelerationInterval))]
    [XmlInclude(typeof(EncoderMode))]
    [XmlInclude(typeof(EncoderSamplingRate))]
    [XmlInclude(typeof(Input0OpMode))]
    [XmlInclude(typeof(Input1OpMode))]
    [XmlInclude(typeof(Input2OpMode))]
    [XmlInclude(typeof(Input3OpMode))]
    [XmlInclude(typeof(InterlockEnabled))]
    [XmlInclude(typeof(AccumulatedStepsSamplingRate))]
    [XmlInclude(typeof(MotorStopped))]
    [XmlInclude(typeof(MotorOverVoltageDetection))]
    [XmlInclude(typeof(MotorRaisedError))]
    [XmlInclude(typeof(Encoders))]
    [XmlInclude(typeof(DigitalInputState))]
    [XmlInclude(typeof(DeviceState))]
    [XmlInclude(typeof(MoveRelative))]
    [XmlInclude(typeof(Motor0MoveRelative))]
    [XmlInclude(typeof(Motor1MoveRelative))]
    [XmlInclude(typeof(Motor2MoveRelative))]
    [XmlInclude(typeof(Motor3MoveRelative))]
    [XmlInclude(typeof(MoveAbsolute))]
    [XmlInclude(typeof(Motor0MoveAbsolute))]
    [XmlInclude(typeof(Motor1MoveAbsolute))]
    [XmlInclude(typeof(Motor2MoveAbsolute))]
    [XmlInclude(typeof(Motor3MoveAbsolute))]
    [XmlInclude(typeof(AccumulatedSteps))]
    [XmlInclude(typeof(Motor0AccumulatedSteps))]
    [XmlInclude(typeof(Motor1AccumulatedSteps))]
    [XmlInclude(typeof(Motor2AccumulatedSteps))]
    [XmlInclude(typeof(Motor3AccumulatedSteps))]
    [XmlInclude(typeof(MaxPosition))]
    [XmlInclude(typeof(Motor0MaxPosition))]
    [XmlInclude(typeof(Motor1MaxPosition))]
    [XmlInclude(typeof(Motor2MaxPosition))]
    [XmlInclude(typeof(Motor3MaxPosition))]
    [XmlInclude(typeof(MinPosition))]
    [XmlInclude(typeof(Motor0MinPosition))]
    [XmlInclude(typeof(Motor1MinPosition))]
    [XmlInclude(typeof(Motor2MinPosition))]
    [XmlInclude(typeof(Motor3MinPosition))]
    [XmlInclude(typeof(StepRelative))]
    [XmlInclude(typeof(Motor0StepRelative))]
    [XmlInclude(typeof(Motor1StepRelative))]
    [XmlInclude(typeof(Motor2StepRelative))]
    [XmlInclude(typeof(Motor3StepRelative))]
    [XmlInclude(typeof(StopMotors))]
    [XmlInclude(typeof(ResetEncoders))]
    [XmlInclude(typeof(TriggerQuickMovement))]
    [XmlInclude(typeof(Motor1QuickMovementPulseDistance))]
    [XmlInclude(typeof(Motor2QuickMovementPulseDistance))]
    [XmlInclude(typeof(Motor1QuickMovementNominalSpeed))]
    [XmlInclude(typeof(Motor2QuickMovementNominalSpeed))]
    [XmlInclude(typeof(Motor1QuickMovementInitialSpeed))]
    [XmlInclude(typeof(Motor2QuickMovementInitialSpeed))]
    [XmlInclude(typeof(Motor1QuickMovementAcceleration))]
    [XmlInclude(typeof(Motor2QuickMovementAcceleration))]
    [XmlInclude(typeof(Motor1QuickMovementDistance))]
    [XmlInclude(typeof(Motor2QuickMovementDistance))]
    [XmlInclude(typeof(Motor0Acceleration))]
    [XmlInclude(typeof(Motor1Acceleration))]
    [XmlInclude(typeof(Motor2Acceleration))]
    [XmlInclude(typeof(Motor3Acceleration))]
    [XmlInclude(typeof(HomeMotors))]
    [XmlInclude(typeof(HomingState))]
    [XmlInclude(typeof(HomingConfig))]
    [XmlInclude(typeof(HomingStepInterval))]
    [XmlInclude(typeof(HomingSlowStepInterval))]
    [XmlInclude(typeof(HomingSearchDistance))]
    [XmlInclude(typeof(HomingBackoff))]
    [Description("Formats a sequence of values as specific StepperDriver register messages.")]
    public partial class Format : FormatBuilder, INamedElement
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Format"/> class.
        /// </summary>
        public Format()
        {
            Register = new EnableDriver();
        }

        string INamedElement.Name => $"{nameof(StepperDriver)}.{GetElementDisplayName(Register)}";
    }

    /// <summary>
    /// Represents a register that enables the driver for a specific motor. If the driver is already enabled, the driver remains enabled.
    /// </summary>
    [Description("Enables the driver for a specific motor. If the driver is already enabled, the driver remains enabled.")]
    public partial class EnableDriver
    {
        /// <summary>
        /// Represents the address of the <see cref="EnableDriver"/> register. This field is constant.
        /// </summary>
        public const int Address = 32;

        /// <summary>
        /// Represents the payload type of the <see cref="EnableDriver"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="EnableDriver"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="EnableDriver"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static StepperMotors GetPayload(HarpMessage message)
        {
            return (StepperMotors)message.GetPayloadByte();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="EnableDriver"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<StepperMotors> GetTimestampedPayload(HarpMessage message)
        {
            var payload = message.GetTimestampedPayloadByte();
            return Timestamped.Create((StepperMotors)payload.Value, payload.Seconds);
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="EnableDriver"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="EnableDriver"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, StepperMotors value)
        {
            return HarpMessage.FromByte(Address, messageType, (byte)value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="EnableDriver"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="EnableDriver"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, StepperMotors value)
        {
            return HarpMessage.FromByte(Address, timestamp, messageType, (byte)value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// EnableDriver register.
    /// </summary>
    /// <seealso cref="EnableDriver"/>
    [Description("Filters and selects timestamped messages from the EnableDriver register.")]
    public partial class TimestampedEnableDriver
    {
        /// <summary>
        /// Represents the address of the <see cref="EnableDriver"/> register. This field is constant.
        /// </summary>
        public const int Address = EnableDriver.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="EnableDriver"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<StepperMotors> GetPayload(HarpMessage message)
        {
            return EnableDriver.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that disables the driver for a specific stepper motor, which prevents current from being sent to the motor or load. If the driver is already disabled, the driver remains disabled.
    /// </summary>
    [Description("Disables the driver for a specific stepper motor, which prevents current from being sent to the motor or load. If the driver is already disabled, the driver remains disabled.")]
    public partial class DisableDriver
    {
        /// <summary>
        /// Represents the address of the <see cref="DisableDriver"/> register. This field is constant.
        /// </summary>
        public const int Address = 33;

        /// <summary>
        /// Represents the payload type of the <see cref="DisableDriver"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="DisableDriver"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="DisableDriver"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static StepperMotors GetPayload(HarpMessage message)
        {
            return (StepperMotors)message.GetPayloadByte();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="DisableDriver"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<StepperMotors> GetTimestampedPayload(HarpMessage message)
        {
            var payload = message.GetTimestampedPayloadByte();
            return Timestamped.Create((StepperMotors)payload.Value, payload.Seconds);
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="DisableDriver"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="DisableDriver"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, StepperMotors value)
        {
            return HarpMessage.FromByte(Address, messageType, (byte)value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="DisableDriver"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="DisableDriver"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, StepperMotors value)
        {
            return HarpMessage.FromByte(Address, timestamp, messageType, (byte)value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// DisableDriver register.
    /// </summary>
    /// <seealso cref="DisableDriver"/>
    [Description("Filters and selects timestamped messages from the DisableDriver register.")]
    public partial class TimestampedDisableDriver
    {
        /// <summary>
        /// Represents the address of the <see cref="DisableDriver"/> register. This field is constant.
        /// </summary>
        public const int Address = DisableDriver.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="DisableDriver"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<StepperMotors> GetPayload(HarpMessage message)
        {
            return DisableDriver.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that specifies a set of port quadrature counters to enable in the device.
    /// </summary>
    [Description("Specifies a set of port quadrature counters to enable in the device.")]
    public partial class EnableEncoders
    {
        /// <summary>
        /// Represents the address of the <see cref="EnableEncoders"/> register. This field is constant.
        /// </summary>
        public const int Address = 34;

        /// <summary>
        /// Represents the payload type of the <see cref="EnableEncoders"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="EnableEncoders"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="EnableEncoders"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static QuadratureEncoders GetPayload(HarpMessage message)
        {
            return (QuadratureEncoders)message.GetPayloadByte();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="EnableEncoders"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<QuadratureEncoders> GetTimestampedPayload(HarpMessage message)
        {
            var payload = message.GetTimestampedPayloadByte();
            return Timestamped.Create((QuadratureEncoders)payload.Value, payload.Seconds);
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="EnableEncoders"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="EnableEncoders"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, QuadratureEncoders value)
        {
            return HarpMessage.FromByte(Address, messageType, (byte)value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="EnableEncoders"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="EnableEncoders"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, QuadratureEncoders value)
        {
            return HarpMessage.FromByte(Address, timestamp, messageType, (byte)value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// EnableEncoders register.
    /// </summary>
    /// <seealso cref="EnableEncoders"/>
    [Description("Filters and selects timestamped messages from the EnableEncoders register.")]
    public partial class TimestampedEnableEncoders
    {
        /// <summary>
        /// Represents the address of the <see cref="EnableEncoders"/> register. This field is constant.
        /// </summary>
        public const int Address = EnableEncoders.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="EnableEncoders"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<QuadratureEncoders> GetPayload(HarpMessage message)
        {
            return EnableEncoders.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that specifies a set of port quadrature counters to disable in the device.
    /// </summary>
    [Description("Specifies a set of port quadrature counters to disable in the device.")]
    public partial class DisableEncoders
    {
        /// <summary>
        /// Represents the address of the <see cref="DisableEncoders"/> register. This field is constant.
        /// </summary>
        public const int Address = 35;

        /// <summary>
        /// Represents the payload type of the <see cref="DisableEncoders"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="DisableEncoders"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="DisableEncoders"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static QuadratureEncoders GetPayload(HarpMessage message)
        {
            return (QuadratureEncoders)message.GetPayloadByte();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="DisableEncoders"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<QuadratureEncoders> GetTimestampedPayload(HarpMessage message)
        {
            var payload = message.GetTimestampedPayloadByte();
            return Timestamped.Create((QuadratureEncoders)payload.Value, payload.Seconds);
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="DisableEncoders"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="DisableEncoders"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, QuadratureEncoders value)
        {
            return HarpMessage.FromByte(Address, messageType, (byte)value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="DisableEncoders"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="DisableEncoders"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, QuadratureEncoders value)
        {
            return HarpMessage.FromByte(Address, timestamp, messageType, (byte)value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// DisableEncoders register.
    /// </summary>
    /// <seealso cref="DisableEncoders"/>
    [Description("Filters and selects timestamped messages from the DisableEncoders register.")]
    public partial class TimestampedDisableEncoders
    {
        /// <summary>
        /// Represents the address of the <see cref="DisableEncoders"/> register. This field is constant.
        /// </summary>
        public const int Address = DisableEncoders.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="DisableEncoders"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<QuadratureEncoders> GetPayload(HarpMessage message)
        {
            return DisableEncoders.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that specifies a set of digital inputs to enable in the device.
    /// </summary>
    [Description("Specifies a set of digital inputs to enable in the device.")]
    public partial class EnableDigitalInputs
    {
        /// <summary>
        /// Represents the address of the <see cref="EnableDigitalInputs"/> register. This field is constant.
        /// </summary>
        public const int Address = 36;

        /// <summary>
        /// Represents the payload type of the <see cref="EnableDigitalInputs"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="EnableDigitalInputs"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="EnableDigitalInputs"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static DigitalInputs GetPayload(HarpMessage message)
        {
            return (DigitalInputs)message.GetPayloadByte();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="EnableDigitalInputs"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<DigitalInputs> GetTimestampedPayload(HarpMessage message)
        {
            var payload = message.GetTimestampedPayloadByte();
            return Timestamped.Create((DigitalInputs)payload.Value, payload.Seconds);
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="EnableDigitalInputs"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="EnableDigitalInputs"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, DigitalInputs value)
        {
            return HarpMessage.FromByte(Address, messageType, (byte)value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="EnableDigitalInputs"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="EnableDigitalInputs"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, DigitalInputs value)
        {
            return HarpMessage.FromByte(Address, timestamp, messageType, (byte)value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// EnableDigitalInputs register.
    /// </summary>
    /// <seealso cref="EnableDigitalInputs"/>
    [Description("Filters and selects timestamped messages from the EnableDigitalInputs register.")]
    public partial class TimestampedEnableDigitalInputs
    {
        /// <summary>
        /// Represents the address of the <see cref="EnableDigitalInputs"/> register. This field is constant.
        /// </summary>
        public const int Address = EnableDigitalInputs.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="EnableDigitalInputs"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<DigitalInputs> GetPayload(HarpMessage message)
        {
            return EnableDigitalInputs.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that specifies a set of digital inputs to disable in the device.
    /// </summary>
    [Description("Specifies a set of digital inputs to disable in the device.")]
    public partial class DisableDigitalInputs
    {
        /// <summary>
        /// Represents the address of the <see cref="DisableDigitalInputs"/> register. This field is constant.
        /// </summary>
        public const int Address = 37;

        /// <summary>
        /// Represents the payload type of the <see cref="DisableDigitalInputs"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="DisableDigitalInputs"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="DisableDigitalInputs"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static DigitalInputs GetPayload(HarpMessage message)
        {
            return (DigitalInputs)message.GetPayloadByte();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="DisableDigitalInputs"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<DigitalInputs> GetTimestampedPayload(HarpMessage message)
        {
            var payload = message.GetTimestampedPayloadByte();
            return Timestamped.Create((DigitalInputs)payload.Value, payload.Seconds);
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="DisableDigitalInputs"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="DisableDigitalInputs"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, DigitalInputs value)
        {
            return HarpMessage.FromByte(Address, messageType, (byte)value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="DisableDigitalInputs"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="DisableDigitalInputs"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, DigitalInputs value)
        {
            return HarpMessage.FromByte(Address, timestamp, messageType, (byte)value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// DisableDigitalInputs register.
    /// </summary>
    /// <seealso cref="DisableDigitalInputs"/>
    [Description("Filters and selects timestamped messages from the DisableDigitalInputs register.")]
    public partial class TimestampedDisableDigitalInputs
    {
        /// <summary>
        /// Represents the address of the <see cref="DisableDigitalInputs"/> register. This field is constant.
        /// </summary>
        public const int Address = DisableDigitalInputs.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="DisableDigitalInputs"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<DigitalInputs> GetPayload(HarpMessage message)
        {
            return DisableDigitalInputs.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that configures the operation mode for motor 0.
    /// </summary>
    [Description("Configures the operation mode for motor 0.")]
    public partial class Motor0OperationMode
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor0OperationMode"/> register. This field is constant.
        /// </summary>
        public const int Address = 38;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor0OperationMode"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="Motor0OperationMode"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor0OperationMode"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static MotorOperationMode GetPayload(HarpMessage message)
        {
            return (MotorOperationMode)message.GetPayloadByte();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor0OperationMode"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<MotorOperationMode> GetTimestampedPayload(HarpMessage message)
        {
            var payload = message.GetTimestampedPayloadByte();
            return Timestamped.Create((MotorOperationMode)payload.Value, payload.Seconds);
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor0OperationMode"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor0OperationMode"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, MotorOperationMode value)
        {
            return HarpMessage.FromByte(Address, messageType, (byte)value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor0OperationMode"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor0OperationMode"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, MotorOperationMode value)
        {
            return HarpMessage.FromByte(Address, timestamp, messageType, (byte)value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor0OperationMode register.
    /// </summary>
    /// <seealso cref="Motor0OperationMode"/>
    [Description("Filters and selects timestamped messages from the Motor0OperationMode register.")]
    public partial class TimestampedMotor0OperationMode
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor0OperationMode"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor0OperationMode.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor0OperationMode"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<MotorOperationMode> GetPayload(HarpMessage message)
        {
            return Motor0OperationMode.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that configures the operation mode for motor 1.
    /// </summary>
    [Description("Configures the operation mode for motor 1.")]
    public partial class Motor1OperationMode
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor1OperationMode"/> register. This field is constant.
        /// </summary>
        public const int Address = 39;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor1OperationMode"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="Motor1OperationMode"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor1OperationMode"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static MotorOperationMode GetPayload(HarpMessage message)
        {
            return (MotorOperationMode)message.GetPayloadByte();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor1OperationMode"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<MotorOperationMode> GetTimestampedPayload(HarpMessage message)
        {
            var payload = message.GetTimestampedPayloadByte();
            return Timestamped.Create((MotorOperationMode)payload.Value, payload.Seconds);
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor1OperationMode"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor1OperationMode"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, MotorOperationMode value)
        {
            return HarpMessage.FromByte(Address, messageType, (byte)value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor1OperationMode"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor1OperationMode"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, MotorOperationMode value)
        {
            return HarpMessage.FromByte(Address, timestamp, messageType, (byte)value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor1OperationMode register.
    /// </summary>
    /// <seealso cref="Motor1OperationMode"/>
    [Description("Filters and selects timestamped messages from the Motor1OperationMode register.")]
    public partial class TimestampedMotor1OperationMode
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor1OperationMode"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor1OperationMode.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor1OperationMode"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<MotorOperationMode> GetPayload(HarpMessage message)
        {
            return Motor1OperationMode.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that configures the operation mode for motor 2.
    /// </summary>
    [Description("Configures the operation mode for motor 2.")]
    public partial class Motor2OperationMode
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor2OperationMode"/> register. This field is constant.
        /// </summary>
        public const int Address = 40;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor2OperationMode"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="Motor2OperationMode"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor2OperationMode"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static MotorOperationMode GetPayload(HarpMessage message)
        {
            return (MotorOperationMode)message.GetPayloadByte();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor2OperationMode"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<MotorOperationMode> GetTimestampedPayload(HarpMessage message)
        {
            var payload = message.GetTimestampedPayloadByte();
            return Timestamped.Create((MotorOperationMode)payload.Value, payload.Seconds);
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor2OperationMode"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor2OperationMode"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, MotorOperationMode value)
        {
            return HarpMessage.FromByte(Address, messageType, (byte)value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor2OperationMode"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor2OperationMode"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, MotorOperationMode value)
        {
            return HarpMessage.FromByte(Address, timestamp, messageType, (byte)value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor2OperationMode register.
    /// </summary>
    /// <seealso cref="Motor2OperationMode"/>
    [Description("Filters and selects timestamped messages from the Motor2OperationMode register.")]
    public partial class TimestampedMotor2OperationMode
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor2OperationMode"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor2OperationMode.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor2OperationMode"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<MotorOperationMode> GetPayload(HarpMessage message)
        {
            return Motor2OperationMode.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that configures the operation mode for motor 3.
    /// </summary>
    [Description("Configures the operation mode for motor 3.")]
    public partial class Motor3OperationMode
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor3OperationMode"/> register. This field is constant.
        /// </summary>
        public const int Address = 41;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor3OperationMode"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="Motor3OperationMode"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor3OperationMode"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static MotorOperationMode GetPayload(HarpMessage message)
        {
            return (MotorOperationMode)message.GetPayloadByte();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor3OperationMode"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<MotorOperationMode> GetTimestampedPayload(HarpMessage message)
        {
            var payload = message.GetTimestampedPayloadByte();
            return Timestamped.Create((MotorOperationMode)payload.Value, payload.Seconds);
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor3OperationMode"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor3OperationMode"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, MotorOperationMode value)
        {
            return HarpMessage.FromByte(Address, messageType, (byte)value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor3OperationMode"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor3OperationMode"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, MotorOperationMode value)
        {
            return HarpMessage.FromByte(Address, timestamp, messageType, (byte)value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor3OperationMode register.
    /// </summary>
    /// <seealso cref="Motor3OperationMode"/>
    [Description("Filters and selects timestamped messages from the Motor3OperationMode register.")]
    public partial class TimestampedMotor3OperationMode
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor3OperationMode"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor3OperationMode.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor3OperationMode"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<MotorOperationMode> GetPayload(HarpMessage message)
        {
            return Motor3OperationMode.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that configures the microstep resolution for motor 0.
    /// </summary>
    [Description("Configures the microstep resolution for motor 0.")]
    public partial class Motor0MicrostepResolution
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor0MicrostepResolution"/> register. This field is constant.
        /// </summary>
        public const int Address = 42;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor0MicrostepResolution"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="Motor0MicrostepResolution"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor0MicrostepResolution"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static MicrostepResolution GetPayload(HarpMessage message)
        {
            return (MicrostepResolution)message.GetPayloadByte();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor0MicrostepResolution"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<MicrostepResolution> GetTimestampedPayload(HarpMessage message)
        {
            var payload = message.GetTimestampedPayloadByte();
            return Timestamped.Create((MicrostepResolution)payload.Value, payload.Seconds);
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor0MicrostepResolution"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor0MicrostepResolution"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, MicrostepResolution value)
        {
            return HarpMessage.FromByte(Address, messageType, (byte)value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor0MicrostepResolution"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor0MicrostepResolution"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, MicrostepResolution value)
        {
            return HarpMessage.FromByte(Address, timestamp, messageType, (byte)value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor0MicrostepResolution register.
    /// </summary>
    /// <seealso cref="Motor0MicrostepResolution"/>
    [Description("Filters and selects timestamped messages from the Motor0MicrostepResolution register.")]
    public partial class TimestampedMotor0MicrostepResolution
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor0MicrostepResolution"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor0MicrostepResolution.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor0MicrostepResolution"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<MicrostepResolution> GetPayload(HarpMessage message)
        {
            return Motor0MicrostepResolution.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that configures the microstep resolution for motor 1.
    /// </summary>
    [Description("Configures the microstep resolution for motor 1.")]
    public partial class Motor1MicrostepResolution
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor1MicrostepResolution"/> register. This field is constant.
        /// </summary>
        public const int Address = 43;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor1MicrostepResolution"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="Motor1MicrostepResolution"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor1MicrostepResolution"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static MicrostepResolution GetPayload(HarpMessage message)
        {
            return (MicrostepResolution)message.GetPayloadByte();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor1MicrostepResolution"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<MicrostepResolution> GetTimestampedPayload(HarpMessage message)
        {
            var payload = message.GetTimestampedPayloadByte();
            return Timestamped.Create((MicrostepResolution)payload.Value, payload.Seconds);
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor1MicrostepResolution"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor1MicrostepResolution"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, MicrostepResolution value)
        {
            return HarpMessage.FromByte(Address, messageType, (byte)value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor1MicrostepResolution"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor1MicrostepResolution"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, MicrostepResolution value)
        {
            return HarpMessage.FromByte(Address, timestamp, messageType, (byte)value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor1MicrostepResolution register.
    /// </summary>
    /// <seealso cref="Motor1MicrostepResolution"/>
    [Description("Filters and selects timestamped messages from the Motor1MicrostepResolution register.")]
    public partial class TimestampedMotor1MicrostepResolution
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor1MicrostepResolution"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor1MicrostepResolution.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor1MicrostepResolution"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<MicrostepResolution> GetPayload(HarpMessage message)
        {
            return Motor1MicrostepResolution.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that configures the microstep resolution for motor 2.
    /// </summary>
    [Description("Configures the microstep resolution for motor 2.")]
    public partial class Motor2MicrostepResolution
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor2MicrostepResolution"/> register. This field is constant.
        /// </summary>
        public const int Address = 44;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor2MicrostepResolution"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="Motor2MicrostepResolution"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor2MicrostepResolution"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static MicrostepResolution GetPayload(HarpMessage message)
        {
            return (MicrostepResolution)message.GetPayloadByte();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor2MicrostepResolution"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<MicrostepResolution> GetTimestampedPayload(HarpMessage message)
        {
            var payload = message.GetTimestampedPayloadByte();
            return Timestamped.Create((MicrostepResolution)payload.Value, payload.Seconds);
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor2MicrostepResolution"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor2MicrostepResolution"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, MicrostepResolution value)
        {
            return HarpMessage.FromByte(Address, messageType, (byte)value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor2MicrostepResolution"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor2MicrostepResolution"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, MicrostepResolution value)
        {
            return HarpMessage.FromByte(Address, timestamp, messageType, (byte)value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor2MicrostepResolution register.
    /// </summary>
    /// <seealso cref="Motor2MicrostepResolution"/>
    [Description("Filters and selects timestamped messages from the Motor2MicrostepResolution register.")]
    public partial class TimestampedMotor2MicrostepResolution
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor2MicrostepResolution"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor2MicrostepResolution.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor2MicrostepResolution"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<MicrostepResolution> GetPayload(HarpMessage message)
        {
            return Motor2MicrostepResolution.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that configures the microstep resolution for motor 3.
    /// </summary>
    [Description("Configures the microstep resolution for motor 3.")]
    public partial class Motor3MicrostepResolution
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor3MicrostepResolution"/> register. This field is constant.
        /// </summary>
        public const int Address = 45;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor3MicrostepResolution"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="Motor3MicrostepResolution"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor3MicrostepResolution"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static MicrostepResolution GetPayload(HarpMessage message)
        {
            return (MicrostepResolution)message.GetPayloadByte();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor3MicrostepResolution"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<MicrostepResolution> GetTimestampedPayload(HarpMessage message)
        {
            var payload = message.GetTimestampedPayloadByte();
            return Timestamped.Create((MicrostepResolution)payload.Value, payload.Seconds);
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor3MicrostepResolution"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor3MicrostepResolution"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, MicrostepResolution value)
        {
            return HarpMessage.FromByte(Address, messageType, (byte)value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor3MicrostepResolution"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor3MicrostepResolution"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, MicrostepResolution value)
        {
            return HarpMessage.FromByte(Address, timestamp, messageType, (byte)value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor3MicrostepResolution register.
    /// </summary>
    /// <seealso cref="Motor3MicrostepResolution"/>
    [Description("Filters and selects timestamped messages from the Motor3MicrostepResolution register.")]
    public partial class TimestampedMotor3MicrostepResolution
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor3MicrostepResolution"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor3MicrostepResolution.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor3MicrostepResolution"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<MicrostepResolution> GetPayload(HarpMessage message)
        {
            return Motor3MicrostepResolution.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that configures the maximum run RMS current per phase for motor 0.
    /// </summary>
    [Description("Configures the maximum run RMS current per phase for motor 0.")]
    public partial class Motor0MaximumRunCurrent
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor0MaximumRunCurrent"/> register. This field is constant.
        /// </summary>
        public const int Address = 46;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor0MaximumRunCurrent"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.Float;

        /// <summary>
        /// Represents the length of the <see cref="Motor0MaximumRunCurrent"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor0MaximumRunCurrent"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static float GetPayload(HarpMessage message)
        {
            return message.GetPayloadSingle();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor0MaximumRunCurrent"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<float> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadSingle();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor0MaximumRunCurrent"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor0MaximumRunCurrent"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, float value)
        {
            return HarpMessage.FromSingle(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor0MaximumRunCurrent"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor0MaximumRunCurrent"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, float value)
        {
            return HarpMessage.FromSingle(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor0MaximumRunCurrent register.
    /// </summary>
    /// <seealso cref="Motor0MaximumRunCurrent"/>
    [Description("Filters and selects timestamped messages from the Motor0MaximumRunCurrent register.")]
    public partial class TimestampedMotor0MaximumRunCurrent
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor0MaximumRunCurrent"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor0MaximumRunCurrent.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor0MaximumRunCurrent"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<float> GetPayload(HarpMessage message)
        {
            return Motor0MaximumRunCurrent.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that configures the maximum run RMS current per phase for motor 1.
    /// </summary>
    [Description("Configures the maximum run RMS current per phase for motor 1.")]
    public partial class Motor1MaximumRunCurrent
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor1MaximumRunCurrent"/> register. This field is constant.
        /// </summary>
        public const int Address = 47;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor1MaximumRunCurrent"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.Float;

        /// <summary>
        /// Represents the length of the <see cref="Motor1MaximumRunCurrent"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor1MaximumRunCurrent"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static float GetPayload(HarpMessage message)
        {
            return message.GetPayloadSingle();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor1MaximumRunCurrent"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<float> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadSingle();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor1MaximumRunCurrent"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor1MaximumRunCurrent"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, float value)
        {
            return HarpMessage.FromSingle(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor1MaximumRunCurrent"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor1MaximumRunCurrent"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, float value)
        {
            return HarpMessage.FromSingle(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor1MaximumRunCurrent register.
    /// </summary>
    /// <seealso cref="Motor1MaximumRunCurrent"/>
    [Description("Filters and selects timestamped messages from the Motor1MaximumRunCurrent register.")]
    public partial class TimestampedMotor1MaximumRunCurrent
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor1MaximumRunCurrent"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor1MaximumRunCurrent.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor1MaximumRunCurrent"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<float> GetPayload(HarpMessage message)
        {
            return Motor1MaximumRunCurrent.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that configures the maximum run RMS current per phase for motor 2.
    /// </summary>
    [Description("Configures the maximum run RMS current per phase for motor 2.")]
    public partial class Motor2MaximumRunCurrent
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor2MaximumRunCurrent"/> register. This field is constant.
        /// </summary>
        public const int Address = 48;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor2MaximumRunCurrent"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.Float;

        /// <summary>
        /// Represents the length of the <see cref="Motor2MaximumRunCurrent"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor2MaximumRunCurrent"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static float GetPayload(HarpMessage message)
        {
            return message.GetPayloadSingle();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor2MaximumRunCurrent"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<float> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadSingle();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor2MaximumRunCurrent"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor2MaximumRunCurrent"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, float value)
        {
            return HarpMessage.FromSingle(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor2MaximumRunCurrent"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor2MaximumRunCurrent"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, float value)
        {
            return HarpMessage.FromSingle(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor2MaximumRunCurrent register.
    /// </summary>
    /// <seealso cref="Motor2MaximumRunCurrent"/>
    [Description("Filters and selects timestamped messages from the Motor2MaximumRunCurrent register.")]
    public partial class TimestampedMotor2MaximumRunCurrent
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor2MaximumRunCurrent"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor2MaximumRunCurrent.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor2MaximumRunCurrent"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<float> GetPayload(HarpMessage message)
        {
            return Motor2MaximumRunCurrent.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that configures the maximum run RMS current per phase for motor 3.
    /// </summary>
    [Description("Configures the maximum run RMS current per phase for motor 3.")]
    public partial class Motor3MaximumRunCurrent
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor3MaximumRunCurrent"/> register. This field is constant.
        /// </summary>
        public const int Address = 49;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor3MaximumRunCurrent"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.Float;

        /// <summary>
        /// Represents the length of the <see cref="Motor3MaximumRunCurrent"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor3MaximumRunCurrent"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static float GetPayload(HarpMessage message)
        {
            return message.GetPayloadSingle();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor3MaximumRunCurrent"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<float> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadSingle();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor3MaximumRunCurrent"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor3MaximumRunCurrent"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, float value)
        {
            return HarpMessage.FromSingle(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor3MaximumRunCurrent"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor3MaximumRunCurrent"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, float value)
        {
            return HarpMessage.FromSingle(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor3MaximumRunCurrent register.
    /// </summary>
    /// <seealso cref="Motor3MaximumRunCurrent"/>
    [Description("Filters and selects timestamped messages from the Motor3MaximumRunCurrent register.")]
    public partial class TimestampedMotor3MaximumRunCurrent
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor3MaximumRunCurrent"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor3MaximumRunCurrent.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor3MaximumRunCurrent"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<float> GetPayload(HarpMessage message)
        {
            return Motor3MaximumRunCurrent.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that configures the hold current reduction for motor 0.
    /// </summary>
    [Description("Configures the hold current reduction for motor 0.")]
    public partial class Motor0HoldCurrentReduction
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor0HoldCurrentReduction"/> register. This field is constant.
        /// </summary>
        public const int Address = 50;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor0HoldCurrentReduction"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="Motor0HoldCurrentReduction"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor0HoldCurrentReduction"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static HoldCurrentReduction GetPayload(HarpMessage message)
        {
            return (HoldCurrentReduction)message.GetPayloadByte();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor0HoldCurrentReduction"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<HoldCurrentReduction> GetTimestampedPayload(HarpMessage message)
        {
            var payload = message.GetTimestampedPayloadByte();
            return Timestamped.Create((HoldCurrentReduction)payload.Value, payload.Seconds);
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor0HoldCurrentReduction"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor0HoldCurrentReduction"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, HoldCurrentReduction value)
        {
            return HarpMessage.FromByte(Address, messageType, (byte)value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor0HoldCurrentReduction"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor0HoldCurrentReduction"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, HoldCurrentReduction value)
        {
            return HarpMessage.FromByte(Address, timestamp, messageType, (byte)value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor0HoldCurrentReduction register.
    /// </summary>
    /// <seealso cref="Motor0HoldCurrentReduction"/>
    [Description("Filters and selects timestamped messages from the Motor0HoldCurrentReduction register.")]
    public partial class TimestampedMotor0HoldCurrentReduction
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor0HoldCurrentReduction"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor0HoldCurrentReduction.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor0HoldCurrentReduction"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<HoldCurrentReduction> GetPayload(HarpMessage message)
        {
            return Motor0HoldCurrentReduction.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that configures the hold current reduction for motor 1.
    /// </summary>
    [Description("Configures the hold current reduction for motor 1.")]
    public partial class Motor1HoldCurrentReduction
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor1HoldCurrentReduction"/> register. This field is constant.
        /// </summary>
        public const int Address = 51;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor1HoldCurrentReduction"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="Motor1HoldCurrentReduction"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor1HoldCurrentReduction"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static HoldCurrentReduction GetPayload(HarpMessage message)
        {
            return (HoldCurrentReduction)message.GetPayloadByte();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor1HoldCurrentReduction"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<HoldCurrentReduction> GetTimestampedPayload(HarpMessage message)
        {
            var payload = message.GetTimestampedPayloadByte();
            return Timestamped.Create((HoldCurrentReduction)payload.Value, payload.Seconds);
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor1HoldCurrentReduction"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor1HoldCurrentReduction"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, HoldCurrentReduction value)
        {
            return HarpMessage.FromByte(Address, messageType, (byte)value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor1HoldCurrentReduction"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor1HoldCurrentReduction"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, HoldCurrentReduction value)
        {
            return HarpMessage.FromByte(Address, timestamp, messageType, (byte)value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor1HoldCurrentReduction register.
    /// </summary>
    /// <seealso cref="Motor1HoldCurrentReduction"/>
    [Description("Filters and selects timestamped messages from the Motor1HoldCurrentReduction register.")]
    public partial class TimestampedMotor1HoldCurrentReduction
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor1HoldCurrentReduction"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor1HoldCurrentReduction.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor1HoldCurrentReduction"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<HoldCurrentReduction> GetPayload(HarpMessage message)
        {
            return Motor1HoldCurrentReduction.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that configures the hold current reduction for motor 2.
    /// </summary>
    [Description("Configures the hold current reduction for motor 2.")]
    public partial class Motor2HoldCurrentReduction
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor2HoldCurrentReduction"/> register. This field is constant.
        /// </summary>
        public const int Address = 52;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor2HoldCurrentReduction"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="Motor2HoldCurrentReduction"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor2HoldCurrentReduction"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static HoldCurrentReduction GetPayload(HarpMessage message)
        {
            return (HoldCurrentReduction)message.GetPayloadByte();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor2HoldCurrentReduction"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<HoldCurrentReduction> GetTimestampedPayload(HarpMessage message)
        {
            var payload = message.GetTimestampedPayloadByte();
            return Timestamped.Create((HoldCurrentReduction)payload.Value, payload.Seconds);
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor2HoldCurrentReduction"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor2HoldCurrentReduction"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, HoldCurrentReduction value)
        {
            return HarpMessage.FromByte(Address, messageType, (byte)value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor2HoldCurrentReduction"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor2HoldCurrentReduction"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, HoldCurrentReduction value)
        {
            return HarpMessage.FromByte(Address, timestamp, messageType, (byte)value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor2HoldCurrentReduction register.
    /// </summary>
    /// <seealso cref="Motor2HoldCurrentReduction"/>
    [Description("Filters and selects timestamped messages from the Motor2HoldCurrentReduction register.")]
    public partial class TimestampedMotor2HoldCurrentReduction
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor2HoldCurrentReduction"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor2HoldCurrentReduction.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor2HoldCurrentReduction"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<HoldCurrentReduction> GetPayload(HarpMessage message)
        {
            return Motor2HoldCurrentReduction.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that configures the hold current reduction for motor 3.
    /// </summary>
    [Description("Configures the hold current reduction for motor 3.")]
    public partial class Motor3HoldCurrentReduction
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor3HoldCurrentReduction"/> register. This field is constant.
        /// </summary>
        public const int Address = 53;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor3HoldCurrentReduction"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="Motor3HoldCurrentReduction"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor3HoldCurrentReduction"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static HoldCurrentReduction GetPayload(HarpMessage message)
        {
            return (HoldCurrentReduction)message.GetPayloadByte();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor3HoldCurrentReduction"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<HoldCurrentReduction> GetTimestampedPayload(HarpMessage message)
        {
            var payload = message.GetTimestampedPayloadByte();
            return Timestamped.Create((HoldCurrentReduction)payload.Value, payload.Seconds);
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor3HoldCurrentReduction"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor3HoldCurrentReduction"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, HoldCurrentReduction value)
        {
            return HarpMessage.FromByte(Address, messageType, (byte)value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor3HoldCurrentReduction"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor3HoldCurrentReduction"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, HoldCurrentReduction value)
        {
            return HarpMessage.FromByte(Address, timestamp, messageType, (byte)value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor3HoldCurrentReduction register.
    /// </summary>
    /// <seealso cref="Motor3HoldCurrentReduction"/>
    [Description("Filters and selects timestamped messages from the Motor3HoldCurrentReduction register.")]
    public partial class TimestampedMotor3HoldCurrentReduction
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor3HoldCurrentReduction"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor3HoldCurrentReduction.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor3HoldCurrentReduction"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<HoldCurrentReduction> GetPayload(HarpMessage message)
        {
            return Motor3HoldCurrentReduction.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that configures the time between step motor pulses (us) when running at nominal speed for motor 0. This is the cruise speed of the trapezoidal profile. The range is 10 to 16000 us (firmware 0.9 allowed 100 to 20000); the upper limit is the 16-bit pulse timer at 0.25 us resolution.
    /// </summary>
    [Description("Configures the time between step motor pulses (us) when running at nominal speed for motor 0. This is the cruise speed of the trapezoidal profile. The range is 10 to 16000 us (firmware 0.9 allowed 100 to 20000); the upper limit is the 16-bit pulse timer at 0.25 us resolution.")]
    public partial class Motor0StepInterval
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor0StepInterval"/> register. This field is constant.
        /// </summary>
        public const int Address = 54;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor0StepInterval"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U16;

        /// <summary>
        /// Represents the length of the <see cref="Motor0StepInterval"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor0StepInterval"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static ushort GetPayload(HarpMessage message)
        {
            return message.GetPayloadUInt16();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor0StepInterval"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<ushort> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadUInt16();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor0StepInterval"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor0StepInterval"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, ushort value)
        {
            return HarpMessage.FromUInt16(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor0StepInterval"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor0StepInterval"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, ushort value)
        {
            return HarpMessage.FromUInt16(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor0StepInterval register.
    /// </summary>
    /// <seealso cref="Motor0StepInterval"/>
    [Description("Filters and selects timestamped messages from the Motor0StepInterval register.")]
    public partial class TimestampedMotor0StepInterval
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor0StepInterval"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor0StepInterval.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor0StepInterval"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<ushort> GetPayload(HarpMessage message)
        {
            return Motor0StepInterval.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that configures the time between step motor pulses (us) when running at nominal speed for motor 1.
    /// </summary>
    [Description("Configures the time between step motor pulses (us) when running at nominal speed for motor 1.")]
    public partial class Motor1StepInterval
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor1StepInterval"/> register. This field is constant.
        /// </summary>
        public const int Address = 55;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor1StepInterval"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U16;

        /// <summary>
        /// Represents the length of the <see cref="Motor1StepInterval"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor1StepInterval"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static ushort GetPayload(HarpMessage message)
        {
            return message.GetPayloadUInt16();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor1StepInterval"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<ushort> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadUInt16();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor1StepInterval"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor1StepInterval"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, ushort value)
        {
            return HarpMessage.FromUInt16(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor1StepInterval"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor1StepInterval"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, ushort value)
        {
            return HarpMessage.FromUInt16(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor1StepInterval register.
    /// </summary>
    /// <seealso cref="Motor1StepInterval"/>
    [Description("Filters and selects timestamped messages from the Motor1StepInterval register.")]
    public partial class TimestampedMotor1StepInterval
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor1StepInterval"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor1StepInterval.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor1StepInterval"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<ushort> GetPayload(HarpMessage message)
        {
            return Motor1StepInterval.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that configures the time between step motor pulses (us) when running at nominal speed for motor 2.
    /// </summary>
    [Description("Configures the time between step motor pulses (us) when running at nominal speed for motor 2.")]
    public partial class Motor2StepInterval
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor2StepInterval"/> register. This field is constant.
        /// </summary>
        public const int Address = 56;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor2StepInterval"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U16;

        /// <summary>
        /// Represents the length of the <see cref="Motor2StepInterval"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor2StepInterval"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static ushort GetPayload(HarpMessage message)
        {
            return message.GetPayloadUInt16();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor2StepInterval"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<ushort> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadUInt16();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor2StepInterval"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor2StepInterval"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, ushort value)
        {
            return HarpMessage.FromUInt16(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor2StepInterval"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor2StepInterval"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, ushort value)
        {
            return HarpMessage.FromUInt16(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor2StepInterval register.
    /// </summary>
    /// <seealso cref="Motor2StepInterval"/>
    [Description("Filters and selects timestamped messages from the Motor2StepInterval register.")]
    public partial class TimestampedMotor2StepInterval
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor2StepInterval"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor2StepInterval.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor2StepInterval"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<ushort> GetPayload(HarpMessage message)
        {
            return Motor2StepInterval.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that configures the time between step motor pulses (us) when running at nominal speed for motor 3.
    /// </summary>
    [Description("Configures the time between step motor pulses (us) when running at nominal speed for motor 3.")]
    public partial class Motor3StepInterval
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor3StepInterval"/> register. This field is constant.
        /// </summary>
        public const int Address = 57;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor3StepInterval"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U16;

        /// <summary>
        /// Represents the length of the <see cref="Motor3StepInterval"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor3StepInterval"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static ushort GetPayload(HarpMessage message)
        {
            return message.GetPayloadUInt16();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor3StepInterval"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<ushort> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadUInt16();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor3StepInterval"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor3StepInterval"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, ushort value)
        {
            return HarpMessage.FromUInt16(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor3StepInterval"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor3StepInterval"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, ushort value)
        {
            return HarpMessage.FromUInt16(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor3StepInterval register.
    /// </summary>
    /// <seealso cref="Motor3StepInterval"/>
    [Description("Filters and selects timestamped messages from the Motor3StepInterval register.")]
    public partial class TimestampedMotor3StepInterval
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor3StepInterval"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor3StepInterval.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor3StepInterval"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<ushort> GetPayload(HarpMessage message)
        {
            return Motor3StepInterval.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that configures the time between step motor pulses (us) used when starting or stopping a movement for motor 0. This is the start/stop speed of the trapezoidal profile. The range is 10 to 16000 us (firmware 0.9 allowed 100 to 20000); the upper limit is the 16-bit pulse timer at 0.25 us resolution.
    /// </summary>
    [Description("Configures the time between step motor pulses (us) used when starting or stopping a movement for motor 0. This is the start/stop speed of the trapezoidal profile. The range is 10 to 16000 us (firmware 0.9 allowed 100 to 20000); the upper limit is the 16-bit pulse timer at 0.25 us resolution.")]
    public partial class Motor0MaximumStepInterval
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor0MaximumStepInterval"/> register. This field is constant.
        /// </summary>
        public const int Address = 58;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor0MaximumStepInterval"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U16;

        /// <summary>
        /// Represents the length of the <see cref="Motor0MaximumStepInterval"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor0MaximumStepInterval"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static ushort GetPayload(HarpMessage message)
        {
            return message.GetPayloadUInt16();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor0MaximumStepInterval"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<ushort> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadUInt16();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor0MaximumStepInterval"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor0MaximumStepInterval"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, ushort value)
        {
            return HarpMessage.FromUInt16(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor0MaximumStepInterval"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor0MaximumStepInterval"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, ushort value)
        {
            return HarpMessage.FromUInt16(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor0MaximumStepInterval register.
    /// </summary>
    /// <seealso cref="Motor0MaximumStepInterval"/>
    [Description("Filters and selects timestamped messages from the Motor0MaximumStepInterval register.")]
    public partial class TimestampedMotor0MaximumStepInterval
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor0MaximumStepInterval"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor0MaximumStepInterval.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor0MaximumStepInterval"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<ushort> GetPayload(HarpMessage message)
        {
            return Motor0MaximumStepInterval.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that configures the time between step motor pulses (us) used when starting or stopping a movement for motor 1.
    /// </summary>
    [Description("Configures the time between step motor pulses (us) used when starting or stopping a movement for motor 1.")]
    public partial class Motor1MaximumStepInterval
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor1MaximumStepInterval"/> register. This field is constant.
        /// </summary>
        public const int Address = 59;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor1MaximumStepInterval"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U16;

        /// <summary>
        /// Represents the length of the <see cref="Motor1MaximumStepInterval"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor1MaximumStepInterval"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static ushort GetPayload(HarpMessage message)
        {
            return message.GetPayloadUInt16();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor1MaximumStepInterval"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<ushort> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadUInt16();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor1MaximumStepInterval"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor1MaximumStepInterval"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, ushort value)
        {
            return HarpMessage.FromUInt16(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor1MaximumStepInterval"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor1MaximumStepInterval"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, ushort value)
        {
            return HarpMessage.FromUInt16(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor1MaximumStepInterval register.
    /// </summary>
    /// <seealso cref="Motor1MaximumStepInterval"/>
    [Description("Filters and selects timestamped messages from the Motor1MaximumStepInterval register.")]
    public partial class TimestampedMotor1MaximumStepInterval
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor1MaximumStepInterval"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor1MaximumStepInterval.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor1MaximumStepInterval"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<ushort> GetPayload(HarpMessage message)
        {
            return Motor1MaximumStepInterval.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that configures the time between step motor pulses (us) used when starting or stopping a movement for motor 2.
    /// </summary>
    [Description("Configures the time between step motor pulses (us) used when starting or stopping a movement for motor 2.")]
    public partial class Motor2MaximumStepInterval
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor2MaximumStepInterval"/> register. This field is constant.
        /// </summary>
        public const int Address = 60;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor2MaximumStepInterval"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U16;

        /// <summary>
        /// Represents the length of the <see cref="Motor2MaximumStepInterval"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor2MaximumStepInterval"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static ushort GetPayload(HarpMessage message)
        {
            return message.GetPayloadUInt16();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor2MaximumStepInterval"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<ushort> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadUInt16();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor2MaximumStepInterval"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor2MaximumStepInterval"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, ushort value)
        {
            return HarpMessage.FromUInt16(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor2MaximumStepInterval"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor2MaximumStepInterval"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, ushort value)
        {
            return HarpMessage.FromUInt16(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor2MaximumStepInterval register.
    /// </summary>
    /// <seealso cref="Motor2MaximumStepInterval"/>
    [Description("Filters and selects timestamped messages from the Motor2MaximumStepInterval register.")]
    public partial class TimestampedMotor2MaximumStepInterval
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor2MaximumStepInterval"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor2MaximumStepInterval.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor2MaximumStepInterval"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<ushort> GetPayload(HarpMessage message)
        {
            return Motor2MaximumStepInterval.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that configures the time between step motor pulses (us) used when starting or stopping a movement for motor 3.
    /// </summary>
    [Description("Configures the time between step motor pulses (us) used when starting or stopping a movement for motor 3.")]
    public partial class Motor3MaximumStepInterval
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor3MaximumStepInterval"/> register. This field is constant.
        /// </summary>
        public const int Address = 61;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor3MaximumStepInterval"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U16;

        /// <summary>
        /// Represents the length of the <see cref="Motor3MaximumStepInterval"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor3MaximumStepInterval"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static ushort GetPayload(HarpMessage message)
        {
            return message.GetPayloadUInt16();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor3MaximumStepInterval"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<ushort> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadUInt16();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor3MaximumStepInterval"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor3MaximumStepInterval"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, ushort value)
        {
            return HarpMessage.FromUInt16(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor3MaximumStepInterval"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor3MaximumStepInterval"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, ushort value)
        {
            return HarpMessage.FromUInt16(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor3MaximumStepInterval register.
    /// </summary>
    /// <seealso cref="Motor3MaximumStepInterval"/>
    [Description("Filters and selects timestamped messages from the Motor3MaximumStepInterval register.")]
    public partial class TimestampedMotor3MaximumStepInterval
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor3MaximumStepInterval"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor3MaximumStepInterval.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor3MaximumStepInterval"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<ushort> GetPayload(HarpMessage message)
        {
            return Motor3MaximumStepInterval.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that deprecated since firmware 1.0, kept for compatibility. Writing this register sets Motor0Acceleration to the constant acceleration that reproduces the duration of the old ramp (which removed this many microseconds from the pulse interval on every pulse). Prefer Motor0Acceleration.
    /// </summary>
    [Description("Deprecated since firmware 1.0, kept for compatibility. Writing this register sets Motor0Acceleration to the constant acceleration that reproduces the duration of the old ramp (which removed this many microseconds from the pulse interval on every pulse). Prefer Motor0Acceleration.")]
    public partial class Motor0StepAccelerationInterval
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor0StepAccelerationInterval"/> register. This field is constant.
        /// </summary>
        public const int Address = 62;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor0StepAccelerationInterval"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U16;

        /// <summary>
        /// Represents the length of the <see cref="Motor0StepAccelerationInterval"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor0StepAccelerationInterval"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static ushort GetPayload(HarpMessage message)
        {
            return message.GetPayloadUInt16();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor0StepAccelerationInterval"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<ushort> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadUInt16();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor0StepAccelerationInterval"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor0StepAccelerationInterval"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, ushort value)
        {
            return HarpMessage.FromUInt16(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor0StepAccelerationInterval"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor0StepAccelerationInterval"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, ushort value)
        {
            return HarpMessage.FromUInt16(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor0StepAccelerationInterval register.
    /// </summary>
    /// <seealso cref="Motor0StepAccelerationInterval"/>
    [Description("Filters and selects timestamped messages from the Motor0StepAccelerationInterval register.")]
    public partial class TimestampedMotor0StepAccelerationInterval
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor0StepAccelerationInterval"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor0StepAccelerationInterval.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor0StepAccelerationInterval"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<ushort> GetPayload(HarpMessage message)
        {
            return Motor0StepAccelerationInterval.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that deprecated since firmware 1.0, see Motor0StepAccelerationInterval. Prefer Motor1Acceleration.
    /// </summary>
    [Description("Deprecated since firmware 1.0, see Motor0StepAccelerationInterval. Prefer Motor1Acceleration.")]
    public partial class Motor1StepAccelerationInterval
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor1StepAccelerationInterval"/> register. This field is constant.
        /// </summary>
        public const int Address = 63;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor1StepAccelerationInterval"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U16;

        /// <summary>
        /// Represents the length of the <see cref="Motor1StepAccelerationInterval"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor1StepAccelerationInterval"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static ushort GetPayload(HarpMessage message)
        {
            return message.GetPayloadUInt16();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor1StepAccelerationInterval"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<ushort> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadUInt16();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor1StepAccelerationInterval"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor1StepAccelerationInterval"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, ushort value)
        {
            return HarpMessage.FromUInt16(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor1StepAccelerationInterval"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor1StepAccelerationInterval"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, ushort value)
        {
            return HarpMessage.FromUInt16(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor1StepAccelerationInterval register.
    /// </summary>
    /// <seealso cref="Motor1StepAccelerationInterval"/>
    [Description("Filters and selects timestamped messages from the Motor1StepAccelerationInterval register.")]
    public partial class TimestampedMotor1StepAccelerationInterval
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor1StepAccelerationInterval"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor1StepAccelerationInterval.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor1StepAccelerationInterval"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<ushort> GetPayload(HarpMessage message)
        {
            return Motor1StepAccelerationInterval.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that deprecated since firmware 1.0, see Motor0StepAccelerationInterval. Prefer Motor2Acceleration.
    /// </summary>
    [Description("Deprecated since firmware 1.0, see Motor0StepAccelerationInterval. Prefer Motor2Acceleration.")]
    public partial class Motor2StepAccelerationInterval
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor2StepAccelerationInterval"/> register. This field is constant.
        /// </summary>
        public const int Address = 64;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor2StepAccelerationInterval"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U16;

        /// <summary>
        /// Represents the length of the <see cref="Motor2StepAccelerationInterval"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor2StepAccelerationInterval"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static ushort GetPayload(HarpMessage message)
        {
            return message.GetPayloadUInt16();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor2StepAccelerationInterval"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<ushort> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadUInt16();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor2StepAccelerationInterval"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor2StepAccelerationInterval"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, ushort value)
        {
            return HarpMessage.FromUInt16(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor2StepAccelerationInterval"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor2StepAccelerationInterval"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, ushort value)
        {
            return HarpMessage.FromUInt16(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor2StepAccelerationInterval register.
    /// </summary>
    /// <seealso cref="Motor2StepAccelerationInterval"/>
    [Description("Filters and selects timestamped messages from the Motor2StepAccelerationInterval register.")]
    public partial class TimestampedMotor2StepAccelerationInterval
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor2StepAccelerationInterval"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor2StepAccelerationInterval.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor2StepAccelerationInterval"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<ushort> GetPayload(HarpMessage message)
        {
            return Motor2StepAccelerationInterval.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that deprecated since firmware 1.0, see Motor0StepAccelerationInterval. Prefer Motor3Acceleration.
    /// </summary>
    [Description("Deprecated since firmware 1.0, see Motor0StepAccelerationInterval. Prefer Motor3Acceleration.")]
    public partial class Motor3StepAccelerationInterval
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor3StepAccelerationInterval"/> register. This field is constant.
        /// </summary>
        public const int Address = 65;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor3StepAccelerationInterval"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U16;

        /// <summary>
        /// Represents the length of the <see cref="Motor3StepAccelerationInterval"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor3StepAccelerationInterval"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static ushort GetPayload(HarpMessage message)
        {
            return message.GetPayloadUInt16();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor3StepAccelerationInterval"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<ushort> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadUInt16();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor3StepAccelerationInterval"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor3StepAccelerationInterval"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, ushort value)
        {
            return HarpMessage.FromUInt16(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor3StepAccelerationInterval"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor3StepAccelerationInterval"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, ushort value)
        {
            return HarpMessage.FromUInt16(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor3StepAccelerationInterval register.
    /// </summary>
    /// <seealso cref="Motor3StepAccelerationInterval"/>
    [Description("Filters and selects timestamped messages from the Motor3StepAccelerationInterval register.")]
    public partial class TimestampedMotor3StepAccelerationInterval
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor3StepAccelerationInterval"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor3StepAccelerationInterval.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor3StepAccelerationInterval"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<ushort> GetPayload(HarpMessage message)
        {
            return Motor3StepAccelerationInterval.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that configures the operation mode of the quadrature encoder.
    /// </summary>
    [Description("Configures the operation mode of the quadrature encoder.")]
    public partial class EncoderMode
    {
        /// <summary>
        /// Represents the address of the <see cref="EncoderMode"/> register. This field is constant.
        /// </summary>
        public const int Address = 66;

        /// <summary>
        /// Represents the payload type of the <see cref="EncoderMode"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="EncoderMode"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="EncoderMode"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static EncoderModeConfig GetPayload(HarpMessage message)
        {
            return (EncoderModeConfig)message.GetPayloadByte();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="EncoderMode"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<EncoderModeConfig> GetTimestampedPayload(HarpMessage message)
        {
            var payload = message.GetTimestampedPayloadByte();
            return Timestamped.Create((EncoderModeConfig)payload.Value, payload.Seconds);
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="EncoderMode"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="EncoderMode"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, EncoderModeConfig value)
        {
            return HarpMessage.FromByte(Address, messageType, (byte)value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="EncoderMode"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="EncoderMode"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, EncoderModeConfig value)
        {
            return HarpMessage.FromByte(Address, timestamp, messageType, (byte)value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// EncoderMode register.
    /// </summary>
    /// <seealso cref="EncoderMode"/>
    [Description("Filters and selects timestamped messages from the EncoderMode register.")]
    public partial class TimestampedEncoderMode
    {
        /// <summary>
        /// Represents the address of the <see cref="EncoderMode"/> register. This field is constant.
        /// </summary>
        public const int Address = EncoderMode.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="EncoderMode"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<EncoderModeConfig> GetPayload(HarpMessage message)
        {
            return EncoderMode.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that configures the sampling rate of the quadrature encoder event.
    /// </summary>
    [Description("Configures the sampling rate of the quadrature encoder event.")]
    public partial class EncoderSamplingRate
    {
        /// <summary>
        /// Represents the address of the <see cref="EncoderSamplingRate"/> register. This field is constant.
        /// </summary>
        public const int Address = 67;

        /// <summary>
        /// Represents the payload type of the <see cref="EncoderSamplingRate"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="EncoderSamplingRate"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="EncoderSamplingRate"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static EncoderSamplingRateConfig GetPayload(HarpMessage message)
        {
            return (EncoderSamplingRateConfig)message.GetPayloadByte();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="EncoderSamplingRate"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<EncoderSamplingRateConfig> GetTimestampedPayload(HarpMessage message)
        {
            var payload = message.GetTimestampedPayloadByte();
            return Timestamped.Create((EncoderSamplingRateConfig)payload.Value, payload.Seconds);
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="EncoderSamplingRate"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="EncoderSamplingRate"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, EncoderSamplingRateConfig value)
        {
            return HarpMessage.FromByte(Address, messageType, (byte)value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="EncoderSamplingRate"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="EncoderSamplingRate"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, EncoderSamplingRateConfig value)
        {
            return HarpMessage.FromByte(Address, timestamp, messageType, (byte)value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// EncoderSamplingRate register.
    /// </summary>
    /// <seealso cref="EncoderSamplingRate"/>
    [Description("Filters and selects timestamped messages from the EncoderSamplingRate register.")]
    public partial class TimestampedEncoderSamplingRate
    {
        /// <summary>
        /// Represents the address of the <see cref="EncoderSamplingRate"/> register. This field is constant.
        /// </summary>
        public const int Address = EncoderSamplingRate.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="EncoderSamplingRate"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<EncoderSamplingRateConfig> GetPayload(HarpMessage message)
        {
            return EncoderSamplingRate.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that configures the operation mode for digital input 0.
    /// </summary>
    [Description("Configures the operation mode for digital input 0.")]
    public partial class Input0OpMode
    {
        /// <summary>
        /// Represents the address of the <see cref="Input0OpMode"/> register. This field is constant.
        /// </summary>
        public const int Address = 68;

        /// <summary>
        /// Represents the payload type of the <see cref="Input0OpMode"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="Input0OpMode"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Input0OpMode"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static InputOpModeConfig GetPayload(HarpMessage message)
        {
            return (InputOpModeConfig)message.GetPayloadByte();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Input0OpMode"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<InputOpModeConfig> GetTimestampedPayload(HarpMessage message)
        {
            var payload = message.GetTimestampedPayloadByte();
            return Timestamped.Create((InputOpModeConfig)payload.Value, payload.Seconds);
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Input0OpMode"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Input0OpMode"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, InputOpModeConfig value)
        {
            return HarpMessage.FromByte(Address, messageType, (byte)value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Input0OpMode"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Input0OpMode"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, InputOpModeConfig value)
        {
            return HarpMessage.FromByte(Address, timestamp, messageType, (byte)value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Input0OpMode register.
    /// </summary>
    /// <seealso cref="Input0OpMode"/>
    [Description("Filters and selects timestamped messages from the Input0OpMode register.")]
    public partial class TimestampedInput0OpMode
    {
        /// <summary>
        /// Represents the address of the <see cref="Input0OpMode"/> register. This field is constant.
        /// </summary>
        public const int Address = Input0OpMode.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Input0OpMode"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<InputOpModeConfig> GetPayload(HarpMessage message)
        {
            return Input0OpMode.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that configures the operation mode for digital input 1.
    /// </summary>
    [Description("Configures the operation mode for digital input 1.")]
    public partial class Input1OpMode
    {
        /// <summary>
        /// Represents the address of the <see cref="Input1OpMode"/> register. This field is constant.
        /// </summary>
        public const int Address = 69;

        /// <summary>
        /// Represents the payload type of the <see cref="Input1OpMode"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="Input1OpMode"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Input1OpMode"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static InputOpModeConfig GetPayload(HarpMessage message)
        {
            return (InputOpModeConfig)message.GetPayloadByte();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Input1OpMode"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<InputOpModeConfig> GetTimestampedPayload(HarpMessage message)
        {
            var payload = message.GetTimestampedPayloadByte();
            return Timestamped.Create((InputOpModeConfig)payload.Value, payload.Seconds);
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Input1OpMode"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Input1OpMode"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, InputOpModeConfig value)
        {
            return HarpMessage.FromByte(Address, messageType, (byte)value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Input1OpMode"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Input1OpMode"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, InputOpModeConfig value)
        {
            return HarpMessage.FromByte(Address, timestamp, messageType, (byte)value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Input1OpMode register.
    /// </summary>
    /// <seealso cref="Input1OpMode"/>
    [Description("Filters and selects timestamped messages from the Input1OpMode register.")]
    public partial class TimestampedInput1OpMode
    {
        /// <summary>
        /// Represents the address of the <see cref="Input1OpMode"/> register. This field is constant.
        /// </summary>
        public const int Address = Input1OpMode.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Input1OpMode"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<InputOpModeConfig> GetPayload(HarpMessage message)
        {
            return Input1OpMode.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that configures the operation mode for digital input 2.
    /// </summary>
    [Description("Configures the operation mode for digital input 2.")]
    public partial class Input2OpMode
    {
        /// <summary>
        /// Represents the address of the <see cref="Input2OpMode"/> register. This field is constant.
        /// </summary>
        public const int Address = 70;

        /// <summary>
        /// Represents the payload type of the <see cref="Input2OpMode"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="Input2OpMode"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Input2OpMode"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static InputOpModeConfig GetPayload(HarpMessage message)
        {
            return (InputOpModeConfig)message.GetPayloadByte();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Input2OpMode"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<InputOpModeConfig> GetTimestampedPayload(HarpMessage message)
        {
            var payload = message.GetTimestampedPayloadByte();
            return Timestamped.Create((InputOpModeConfig)payload.Value, payload.Seconds);
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Input2OpMode"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Input2OpMode"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, InputOpModeConfig value)
        {
            return HarpMessage.FromByte(Address, messageType, (byte)value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Input2OpMode"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Input2OpMode"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, InputOpModeConfig value)
        {
            return HarpMessage.FromByte(Address, timestamp, messageType, (byte)value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Input2OpMode register.
    /// </summary>
    /// <seealso cref="Input2OpMode"/>
    [Description("Filters and selects timestamped messages from the Input2OpMode register.")]
    public partial class TimestampedInput2OpMode
    {
        /// <summary>
        /// Represents the address of the <see cref="Input2OpMode"/> register. This field is constant.
        /// </summary>
        public const int Address = Input2OpMode.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Input2OpMode"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<InputOpModeConfig> GetPayload(HarpMessage message)
        {
            return Input2OpMode.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that configures the operation mode for digital input 3.
    /// </summary>
    [Description("Configures the operation mode for digital input 3.")]
    public partial class Input3OpMode
    {
        /// <summary>
        /// Represents the address of the <see cref="Input3OpMode"/> register. This field is constant.
        /// </summary>
        public const int Address = 71;

        /// <summary>
        /// Represents the payload type of the <see cref="Input3OpMode"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="Input3OpMode"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Input3OpMode"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static InputOpModeConfig GetPayload(HarpMessage message)
        {
            return (InputOpModeConfig)message.GetPayloadByte();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Input3OpMode"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<InputOpModeConfig> GetTimestampedPayload(HarpMessage message)
        {
            var payload = message.GetTimestampedPayloadByte();
            return Timestamped.Create((InputOpModeConfig)payload.Value, payload.Seconds);
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Input3OpMode"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Input3OpMode"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, InputOpModeConfig value)
        {
            return HarpMessage.FromByte(Address, messageType, (byte)value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Input3OpMode"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Input3OpMode"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, InputOpModeConfig value)
        {
            return HarpMessage.FromByte(Address, timestamp, messageType, (byte)value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Input3OpMode register.
    /// </summary>
    /// <seealso cref="Input3OpMode"/>
    [Description("Filters and selects timestamped messages from the Input3OpMode register.")]
    public partial class TimestampedInput3OpMode
    {
        /// <summary>
        /// Represents the address of the <see cref="Input3OpMode"/> register. This field is constant.
        /// </summary>
        public const int Address = Input3OpMode.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Input3OpMode"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<InputOpModeConfig> GetPayload(HarpMessage message)
        {
            return Input3OpMode.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that configures the external interlock connector state required for the device to be enabled.
    /// </summary>
    [Description("Configures the external interlock connector state required for the device to be enabled.")]
    public partial class InterlockEnabled
    {
        /// <summary>
        /// Represents the address of the <see cref="InterlockEnabled"/> register. This field is constant.
        /// </summary>
        public const int Address = 72;

        /// <summary>
        /// Represents the payload type of the <see cref="InterlockEnabled"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="InterlockEnabled"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="InterlockEnabled"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static InterlockEnabledConfig GetPayload(HarpMessage message)
        {
            return (InterlockEnabledConfig)message.GetPayloadByte();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="InterlockEnabled"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<InterlockEnabledConfig> GetTimestampedPayload(HarpMessage message)
        {
            var payload = message.GetTimestampedPayloadByte();
            return Timestamped.Create((InterlockEnabledConfig)payload.Value, payload.Seconds);
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="InterlockEnabled"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="InterlockEnabled"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, InterlockEnabledConfig value)
        {
            return HarpMessage.FromByte(Address, messageType, (byte)value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="InterlockEnabled"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="InterlockEnabled"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, InterlockEnabledConfig value)
        {
            return HarpMessage.FromByte(Address, timestamp, messageType, (byte)value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// InterlockEnabled register.
    /// </summary>
    /// <seealso cref="InterlockEnabled"/>
    [Description("Filters and selects timestamped messages from the InterlockEnabled register.")]
    public partial class TimestampedInterlockEnabled
    {
        /// <summary>
        /// Represents the address of the <see cref="InterlockEnabled"/> register. This field is constant.
        /// </summary>
        public const int Address = InterlockEnabled.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="InterlockEnabled"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<InterlockEnabledConfig> GetPayload(HarpMessage message)
        {
            return InterlockEnabled.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that configures the dispatch rate of the accumulated steps event.
    /// </summary>
    [Description("Configures the dispatch rate of the accumulated steps event.")]
    public partial class AccumulatedStepsSamplingRate
    {
        /// <summary>
        /// Represents the address of the <see cref="AccumulatedStepsSamplingRate"/> register. This field is constant.
        /// </summary>
        public const int Address = 73;

        /// <summary>
        /// Represents the payload type of the <see cref="AccumulatedStepsSamplingRate"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="AccumulatedStepsSamplingRate"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="AccumulatedStepsSamplingRate"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static AccumulatedStepsSamplingRateConfig GetPayload(HarpMessage message)
        {
            return (AccumulatedStepsSamplingRateConfig)message.GetPayloadByte();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="AccumulatedStepsSamplingRate"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<AccumulatedStepsSamplingRateConfig> GetTimestampedPayload(HarpMessage message)
        {
            var payload = message.GetTimestampedPayloadByte();
            return Timestamped.Create((AccumulatedStepsSamplingRateConfig)payload.Value, payload.Seconds);
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="AccumulatedStepsSamplingRate"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="AccumulatedStepsSamplingRate"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, AccumulatedStepsSamplingRateConfig value)
        {
            return HarpMessage.FromByte(Address, messageType, (byte)value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="AccumulatedStepsSamplingRate"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="AccumulatedStepsSamplingRate"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, AccumulatedStepsSamplingRateConfig value)
        {
            return HarpMessage.FromByte(Address, timestamp, messageType, (byte)value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// AccumulatedStepsSamplingRate register.
    /// </summary>
    /// <seealso cref="AccumulatedStepsSamplingRate"/>
    [Description("Filters and selects timestamped messages from the AccumulatedStepsSamplingRate register.")]
    public partial class TimestampedAccumulatedStepsSamplingRate
    {
        /// <summary>
        /// Represents the address of the <see cref="AccumulatedStepsSamplingRate"/> register. This field is constant.
        /// </summary>
        public const int Address = AccumulatedStepsSamplingRate.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="AccumulatedStepsSamplingRate"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<AccumulatedStepsSamplingRateConfig> GetPayload(HarpMessage message)
        {
            return AccumulatedStepsSamplingRate.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that emitted when any of the motors stops.
    /// </summary>
    [Description("Emitted when any of the motors stops.")]
    public partial class MotorStopped
    {
        /// <summary>
        /// Represents the address of the <see cref="MotorStopped"/> register. This field is constant.
        /// </summary>
        public const int Address = 74;

        /// <summary>
        /// Represents the payload type of the <see cref="MotorStopped"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="MotorStopped"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        static MotorStoppedPayload ParsePayload(byte payload)
        {
            MotorStoppedPayload result;
            result.State = (StepperMotors)(byte)(payload & 0xF);
            result.Changed = (StepperMotors)(byte)((payload & 0xF0) >> 4);
            return result;
        }

        static byte FormatPayload(MotorStoppedPayload value)
        {
            byte result;
            result = (byte)((byte)value.State & 0xF);
            result |= (byte)(((byte)value.Changed << 4) & 0xF0);
            return result;
        }

        /// <summary>
        /// Returns the payload data for <see cref="MotorStopped"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static MotorStoppedPayload GetPayload(HarpMessage message)
        {
            return ParsePayload(message.GetPayloadByte());
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="MotorStopped"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<MotorStoppedPayload> GetTimestampedPayload(HarpMessage message)
        {
            var payload = message.GetTimestampedPayloadByte();
            return Timestamped.Create(ParsePayload(payload.Value), payload.Seconds);
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="MotorStopped"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="MotorStopped"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, MotorStoppedPayload value)
        {
            return HarpMessage.FromByte(Address, messageType, FormatPayload(value));
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="MotorStopped"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="MotorStopped"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, MotorStoppedPayload value)
        {
            return HarpMessage.FromByte(Address, timestamp, messageType, FormatPayload(value));
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// MotorStopped register.
    /// </summary>
    /// <seealso cref="MotorStopped"/>
    [Description("Filters and selects timestamped messages from the MotorStopped register.")]
    public partial class TimestampedMotorStopped
    {
        /// <summary>
        /// Represents the address of the <see cref="MotorStopped"/> register. This field is constant.
        /// </summary>
        public const int Address = MotorStopped.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="MotorStopped"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<MotorStoppedPayload> GetPayload(HarpMessage message)
        {
            return MotorStopped.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that contains a bit mask specifying the motor where the over voltage detection and protection mechanism occurred, which can happen when the there's a quick deceleration from a high velocity or when the motor stalls (not implemented).
    /// </summary>
    [Description("Contains a bit mask specifying the motor where the over voltage detection and protection mechanism occurred, which can happen when the there's a quick deceleration from a high velocity or when the motor stalls (not implemented).")]
    public partial class MotorOverVoltageDetection
    {
        /// <summary>
        /// Represents the address of the <see cref="MotorOverVoltageDetection"/> register. This field is constant.
        /// </summary>
        public const int Address = 75;

        /// <summary>
        /// Represents the payload type of the <see cref="MotorOverVoltageDetection"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="MotorOverVoltageDetection"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="MotorOverVoltageDetection"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static StepperMotors GetPayload(HarpMessage message)
        {
            return (StepperMotors)message.GetPayloadByte();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="MotorOverVoltageDetection"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<StepperMotors> GetTimestampedPayload(HarpMessage message)
        {
            var payload = message.GetTimestampedPayloadByte();
            return Timestamped.Create((StepperMotors)payload.Value, payload.Seconds);
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="MotorOverVoltageDetection"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="MotorOverVoltageDetection"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, StepperMotors value)
        {
            return HarpMessage.FromByte(Address, messageType, (byte)value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="MotorOverVoltageDetection"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="MotorOverVoltageDetection"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, StepperMotors value)
        {
            return HarpMessage.FromByte(Address, timestamp, messageType, (byte)value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// MotorOverVoltageDetection register.
    /// </summary>
    /// <seealso cref="MotorOverVoltageDetection"/>
    [Description("Filters and selects timestamped messages from the MotorOverVoltageDetection register.")]
    public partial class TimestampedMotorOverVoltageDetection
    {
        /// <summary>
        /// Represents the address of the <see cref="MotorOverVoltageDetection"/> register. This field is constant.
        /// </summary>
        public const int Address = MotorOverVoltageDetection.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="MotorOverVoltageDetection"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<StepperMotors> GetPayload(HarpMessage message)
        {
            return MotorOverVoltageDetection.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that contains a bit mask specifying the motor that triggered the error which can be happen in case of short-circuit or driver temperature above 165 degrees celsius.
    /// </summary>
    [Description("Contains a bit mask specifying the motor that triggered the error which can be happen in case of short-circuit or driver temperature above 165 degrees celsius.")]
    public partial class MotorRaisedError
    {
        /// <summary>
        /// Represents the address of the <see cref="MotorRaisedError"/> register. This field is constant.
        /// </summary>
        public const int Address = 76;

        /// <summary>
        /// Represents the payload type of the <see cref="MotorRaisedError"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="MotorRaisedError"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="MotorRaisedError"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static StepperMotors GetPayload(HarpMessage message)
        {
            return (StepperMotors)message.GetPayloadByte();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="MotorRaisedError"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<StepperMotors> GetTimestampedPayload(HarpMessage message)
        {
            var payload = message.GetTimestampedPayloadByte();
            return Timestamped.Create((StepperMotors)payload.Value, payload.Seconds);
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="MotorRaisedError"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="MotorRaisedError"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, StepperMotors value)
        {
            return HarpMessage.FromByte(Address, messageType, (byte)value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="MotorRaisedError"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="MotorRaisedError"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, StepperMotors value)
        {
            return HarpMessage.FromByte(Address, timestamp, messageType, (byte)value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// MotorRaisedError register.
    /// </summary>
    /// <seealso cref="MotorRaisedError"/>
    [Description("Filters and selects timestamped messages from the MotorRaisedError register.")]
    public partial class TimestampedMotorRaisedError
    {
        /// <summary>
        /// Represents the address of the <see cref="MotorRaisedError"/> register. This field is constant.
        /// </summary>
        public const int Address = MotorRaisedError.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="MotorRaisedError"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<StepperMotors> GetPayload(HarpMessage message)
        {
            return MotorRaisedError.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that contains the quadrature encoder readings.
    /// </summary>
    [Description("Contains the quadrature encoder readings.")]
    public partial class Encoders
    {
        /// <summary>
        /// Represents the address of the <see cref="Encoders"/> register. This field is constant.
        /// </summary>
        public const int Address = 77;

        /// <summary>
        /// Represents the payload type of the <see cref="Encoders"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.S16;

        /// <summary>
        /// Represents the length of the <see cref="Encoders"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 3;

        static EncodersPayload ParsePayload(short[] payload)
        {
            EncodersPayload result;
            result.Encoder0 = payload[0];
            result.Encoder1 = payload[1];
            result.Encoder2 = payload[2];
            return result;
        }

        static short[] FormatPayload(EncodersPayload value)
        {
            short[] result;
            result = new short[3];
            result[0] = value.Encoder0;
            result[1] = value.Encoder1;
            result[2] = value.Encoder2;
            return result;
        }

        /// <summary>
        /// Returns the payload data for <see cref="Encoders"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static EncodersPayload GetPayload(HarpMessage message)
        {
            return ParsePayload(message.GetPayloadArray<short>());
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Encoders"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<EncodersPayload> GetTimestampedPayload(HarpMessage message)
        {
            var payload = message.GetTimestampedPayloadArray<short>();
            return Timestamped.Create(ParsePayload(payload.Value), payload.Seconds);
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Encoders"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Encoders"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, EncodersPayload value)
        {
            return HarpMessage.FromInt16(Address, messageType, FormatPayload(value));
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Encoders"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Encoders"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, EncodersPayload value)
        {
            return HarpMessage.FromInt16(Address, timestamp, messageType, FormatPayload(value));
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Encoders register.
    /// </summary>
    /// <seealso cref="Encoders"/>
    [Description("Filters and selects timestamped messages from the Encoders register.")]
    public partial class TimestampedEncoders
    {
        /// <summary>
        /// Represents the address of the <see cref="Encoders"/> register. This field is constant.
        /// </summary>
        public const int Address = Encoders.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Encoders"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<EncodersPayload> GetPayload(HarpMessage message)
        {
            return Encoders.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that reflects the state of the digital input lines.
    /// </summary>
    [Description("Reflects the state of the digital input lines.")]
    public partial class DigitalInputState
    {
        /// <summary>
        /// Represents the address of the <see cref="DigitalInputState"/> register. This field is constant.
        /// </summary>
        public const int Address = 78;

        /// <summary>
        /// Represents the payload type of the <see cref="DigitalInputState"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="DigitalInputState"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="DigitalInputState"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static DigitalInputStates GetPayload(HarpMessage message)
        {
            return (DigitalInputStates)message.GetPayloadByte();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="DigitalInputState"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<DigitalInputStates> GetTimestampedPayload(HarpMessage message)
        {
            var payload = message.GetTimestampedPayloadByte();
            return Timestamped.Create((DigitalInputStates)payload.Value, payload.Seconds);
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="DigitalInputState"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="DigitalInputState"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, DigitalInputStates value)
        {
            return HarpMessage.FromByte(Address, messageType, (byte)value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="DigitalInputState"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="DigitalInputState"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, DigitalInputStates value)
        {
            return HarpMessage.FromByte(Address, timestamp, messageType, (byte)value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// DigitalInputState register.
    /// </summary>
    /// <seealso cref="DigitalInputState"/>
    [Description("Filters and selects timestamped messages from the DigitalInputState register.")]
    public partial class TimestampedDigitalInputState
    {
        /// <summary>
        /// Represents the address of the <see cref="DigitalInputState"/> register. This field is constant.
        /// </summary>
        public const int Address = DigitalInputState.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="DigitalInputState"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<DigitalInputStates> GetPayload(HarpMessage message)
        {
            return DigitalInputState.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that contains the state of the device.
    /// </summary>
    [Description("Contains the state of the device.")]
    public partial class DeviceState
    {
        /// <summary>
        /// Represents the address of the <see cref="DeviceState"/> register. This field is constant.
        /// </summary>
        public const int Address = 79;

        /// <summary>
        /// Represents the payload type of the <see cref="DeviceState"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="DeviceState"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="DeviceState"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static DeviceStateMode GetPayload(HarpMessage message)
        {
            return (DeviceStateMode)message.GetPayloadByte();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="DeviceState"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<DeviceStateMode> GetTimestampedPayload(HarpMessage message)
        {
            var payload = message.GetTimestampedPayloadByte();
            return Timestamped.Create((DeviceStateMode)payload.Value, payload.Seconds);
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="DeviceState"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="DeviceState"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, DeviceStateMode value)
        {
            return HarpMessage.FromByte(Address, messageType, (byte)value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="DeviceState"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="DeviceState"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, DeviceStateMode value)
        {
            return HarpMessage.FromByte(Address, timestamp, messageType, (byte)value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// DeviceState register.
    /// </summary>
    /// <seealso cref="DeviceState"/>
    [Description("Filters and selects timestamped messages from the DeviceState register.")]
    public partial class TimestampedDeviceState
    {
        /// <summary>
        /// Represents the address of the <see cref="DeviceState"/> register. This field is constant.
        /// </summary>
        public const int Address = DeviceState.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="DeviceState"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<DeviceStateMode> GetPayload(HarpMessage message)
        {
            return DeviceState.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that moves all motors by the number of steps written in this array register and set the direction according to the value's signal. If a motor is disable, the user should set the value to 0.
    /// </summary>
    [Description("Moves all motors by the number of steps written in this array register and set the direction according to the value's signal. If a motor is disable, the user should set the value to 0.")]
    public partial class MoveRelative
    {
        /// <summary>
        /// Represents the address of the <see cref="MoveRelative"/> register. This field is constant.
        /// </summary>
        public const int Address = 80;

        /// <summary>
        /// Represents the payload type of the <see cref="MoveRelative"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.S32;

        /// <summary>
        /// Represents the length of the <see cref="MoveRelative"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 4;

        static MoveRelativePayload ParsePayload(int[] payload)
        {
            MoveRelativePayload result;
            result.Motor0 = payload[0];
            result.Motor1 = payload[1];
            result.Motor2 = payload[2];
            result.Motor3 = payload[3];
            return result;
        }

        static int[] FormatPayload(MoveRelativePayload value)
        {
            int[] result;
            result = new int[4];
            result[0] = value.Motor0;
            result[1] = value.Motor1;
            result[2] = value.Motor2;
            result[3] = value.Motor3;
            return result;
        }

        /// <summary>
        /// Returns the payload data for <see cref="MoveRelative"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static MoveRelativePayload GetPayload(HarpMessage message)
        {
            return ParsePayload(message.GetPayloadArray<int>());
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="MoveRelative"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<MoveRelativePayload> GetTimestampedPayload(HarpMessage message)
        {
            var payload = message.GetTimestampedPayloadArray<int>();
            return Timestamped.Create(ParsePayload(payload.Value), payload.Seconds);
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="MoveRelative"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="MoveRelative"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, MoveRelativePayload value)
        {
            return HarpMessage.FromInt32(Address, messageType, FormatPayload(value));
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="MoveRelative"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="MoveRelative"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, MoveRelativePayload value)
        {
            return HarpMessage.FromInt32(Address, timestamp, messageType, FormatPayload(value));
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// MoveRelative register.
    /// </summary>
    /// <seealso cref="MoveRelative"/>
    [Description("Filters and selects timestamped messages from the MoveRelative register.")]
    public partial class TimestampedMoveRelative
    {
        /// <summary>
        /// Represents the address of the <see cref="MoveRelative"/> register. This field is constant.
        /// </summary>
        public const int Address = MoveRelative.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="MoveRelative"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<MoveRelativePayload> GetPayload(HarpMessage message)
        {
            return MoveRelative.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that moves motor 0 by the number of steps written in this register and set the direction according to the value's signal.
    /// </summary>
    [Description("Moves motor 0 by the number of steps written in this register and set the direction according to the value's signal.")]
    public partial class Motor0MoveRelative
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor0MoveRelative"/> register. This field is constant.
        /// </summary>
        public const int Address = 81;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor0MoveRelative"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.S32;

        /// <summary>
        /// Represents the length of the <see cref="Motor0MoveRelative"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor0MoveRelative"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static int GetPayload(HarpMessage message)
        {
            return message.GetPayloadInt32();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor0MoveRelative"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<int> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadInt32();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor0MoveRelative"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor0MoveRelative"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, int value)
        {
            return HarpMessage.FromInt32(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor0MoveRelative"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor0MoveRelative"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, int value)
        {
            return HarpMessage.FromInt32(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor0MoveRelative register.
    /// </summary>
    /// <seealso cref="Motor0MoveRelative"/>
    [Description("Filters and selects timestamped messages from the Motor0MoveRelative register.")]
    public partial class TimestampedMotor0MoveRelative
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor0MoveRelative"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor0MoveRelative.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor0MoveRelative"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<int> GetPayload(HarpMessage message)
        {
            return Motor0MoveRelative.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that moves motor 1 by the number of steps written in this register and set the direction according to the value's signal.
    /// </summary>
    [Description("Moves motor 1 by the number of steps written in this register and set the direction according to the value's signal.")]
    public partial class Motor1MoveRelative
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor1MoveRelative"/> register. This field is constant.
        /// </summary>
        public const int Address = 82;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor1MoveRelative"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.S32;

        /// <summary>
        /// Represents the length of the <see cref="Motor1MoveRelative"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor1MoveRelative"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static int GetPayload(HarpMessage message)
        {
            return message.GetPayloadInt32();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor1MoveRelative"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<int> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadInt32();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor1MoveRelative"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor1MoveRelative"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, int value)
        {
            return HarpMessage.FromInt32(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor1MoveRelative"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor1MoveRelative"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, int value)
        {
            return HarpMessage.FromInt32(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor1MoveRelative register.
    /// </summary>
    /// <seealso cref="Motor1MoveRelative"/>
    [Description("Filters and selects timestamped messages from the Motor1MoveRelative register.")]
    public partial class TimestampedMotor1MoveRelative
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor1MoveRelative"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor1MoveRelative.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor1MoveRelative"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<int> GetPayload(HarpMessage message)
        {
            return Motor1MoveRelative.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that moves motor 2 by the number of steps written in this register and set the direction according to the value's signal.
    /// </summary>
    [Description("Moves motor 2 by the number of steps written in this register and set the direction according to the value's signal.")]
    public partial class Motor2MoveRelative
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor2MoveRelative"/> register. This field is constant.
        /// </summary>
        public const int Address = 83;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor2MoveRelative"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.S32;

        /// <summary>
        /// Represents the length of the <see cref="Motor2MoveRelative"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor2MoveRelative"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static int GetPayload(HarpMessage message)
        {
            return message.GetPayloadInt32();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor2MoveRelative"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<int> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadInt32();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor2MoveRelative"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor2MoveRelative"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, int value)
        {
            return HarpMessage.FromInt32(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor2MoveRelative"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor2MoveRelative"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, int value)
        {
            return HarpMessage.FromInt32(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor2MoveRelative register.
    /// </summary>
    /// <seealso cref="Motor2MoveRelative"/>
    [Description("Filters and selects timestamped messages from the Motor2MoveRelative register.")]
    public partial class TimestampedMotor2MoveRelative
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor2MoveRelative"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor2MoveRelative.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor2MoveRelative"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<int> GetPayload(HarpMessage message)
        {
            return Motor2MoveRelative.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that moves motor 3 by the number of steps written in this register and set the direction according to the value's signal.
    /// </summary>
    [Description("Moves motor 3 by the number of steps written in this register and set the direction according to the value's signal.")]
    public partial class Motor3MoveRelative
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor3MoveRelative"/> register. This field is constant.
        /// </summary>
        public const int Address = 84;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor3MoveRelative"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.S32;

        /// <summary>
        /// Represents the length of the <see cref="Motor3MoveRelative"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor3MoveRelative"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static int GetPayload(HarpMessage message)
        {
            return message.GetPayloadInt32();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor3MoveRelative"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<int> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadInt32();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor3MoveRelative"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor3MoveRelative"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, int value)
        {
            return HarpMessage.FromInt32(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor3MoveRelative"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor3MoveRelative"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, int value)
        {
            return HarpMessage.FromInt32(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor3MoveRelative register.
    /// </summary>
    /// <seealso cref="Motor3MoveRelative"/>
    [Description("Filters and selects timestamped messages from the Motor3MoveRelative register.")]
    public partial class TimestampedMotor3MoveRelative
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor3MoveRelative"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor3MoveRelative.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor3MoveRelative"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<int> GetPayload(HarpMessage message)
        {
            return Motor3MoveRelative.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that moves all motors to the absolute position written in this array register. If a motor is disable, the user should set the value to 0.
    /// </summary>
    [Description("Moves all motors to the absolute position written in this array register. If a motor is disable, the user should set the value to 0.")]
    public partial class MoveAbsolute
    {
        /// <summary>
        /// Represents the address of the <see cref="MoveAbsolute"/> register. This field is constant.
        /// </summary>
        public const int Address = 85;

        /// <summary>
        /// Represents the payload type of the <see cref="MoveAbsolute"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.S32;

        /// <summary>
        /// Represents the length of the <see cref="MoveAbsolute"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 4;

        static MoveAbsolutePayload ParsePayload(int[] payload)
        {
            MoveAbsolutePayload result;
            result.Motor0 = payload[0];
            result.Motor1 = payload[1];
            result.Motor2 = payload[2];
            result.Motor3 = payload[3];
            return result;
        }

        static int[] FormatPayload(MoveAbsolutePayload value)
        {
            int[] result;
            result = new int[4];
            result[0] = value.Motor0;
            result[1] = value.Motor1;
            result[2] = value.Motor2;
            result[3] = value.Motor3;
            return result;
        }

        /// <summary>
        /// Returns the payload data for <see cref="MoveAbsolute"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static MoveAbsolutePayload GetPayload(HarpMessage message)
        {
            return ParsePayload(message.GetPayloadArray<int>());
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="MoveAbsolute"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<MoveAbsolutePayload> GetTimestampedPayload(HarpMessage message)
        {
            var payload = message.GetTimestampedPayloadArray<int>();
            return Timestamped.Create(ParsePayload(payload.Value), payload.Seconds);
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="MoveAbsolute"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="MoveAbsolute"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, MoveAbsolutePayload value)
        {
            return HarpMessage.FromInt32(Address, messageType, FormatPayload(value));
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="MoveAbsolute"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="MoveAbsolute"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, MoveAbsolutePayload value)
        {
            return HarpMessage.FromInt32(Address, timestamp, messageType, FormatPayload(value));
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// MoveAbsolute register.
    /// </summary>
    /// <seealso cref="MoveAbsolute"/>
    [Description("Filters and selects timestamped messages from the MoveAbsolute register.")]
    public partial class TimestampedMoveAbsolute
    {
        /// <summary>
        /// Represents the address of the <see cref="MoveAbsolute"/> register. This field is constant.
        /// </summary>
        public const int Address = MoveAbsolute.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="MoveAbsolute"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<MoveAbsolutePayload> GetPayload(HarpMessage message)
        {
            return MoveAbsolute.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that moves motor 0 to the absolute position written in this register.
    /// </summary>
    [Description("Moves motor 0 to the absolute position written in this register.")]
    public partial class Motor0MoveAbsolute
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor0MoveAbsolute"/> register. This field is constant.
        /// </summary>
        public const int Address = 86;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor0MoveAbsolute"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.S32;

        /// <summary>
        /// Represents the length of the <see cref="Motor0MoveAbsolute"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor0MoveAbsolute"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static int GetPayload(HarpMessage message)
        {
            return message.GetPayloadInt32();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor0MoveAbsolute"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<int> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadInt32();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor0MoveAbsolute"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor0MoveAbsolute"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, int value)
        {
            return HarpMessage.FromInt32(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor0MoveAbsolute"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor0MoveAbsolute"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, int value)
        {
            return HarpMessage.FromInt32(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor0MoveAbsolute register.
    /// </summary>
    /// <seealso cref="Motor0MoveAbsolute"/>
    [Description("Filters and selects timestamped messages from the Motor0MoveAbsolute register.")]
    public partial class TimestampedMotor0MoveAbsolute
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor0MoveAbsolute"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor0MoveAbsolute.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor0MoveAbsolute"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<int> GetPayload(HarpMessage message)
        {
            return Motor0MoveAbsolute.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that moves motor 1 to the absolute position written in this register.
    /// </summary>
    [Description("Moves motor 1 to the absolute position written in this register.")]
    public partial class Motor1MoveAbsolute
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor1MoveAbsolute"/> register. This field is constant.
        /// </summary>
        public const int Address = 87;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor1MoveAbsolute"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.S32;

        /// <summary>
        /// Represents the length of the <see cref="Motor1MoveAbsolute"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor1MoveAbsolute"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static int GetPayload(HarpMessage message)
        {
            return message.GetPayloadInt32();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor1MoveAbsolute"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<int> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadInt32();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor1MoveAbsolute"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor1MoveAbsolute"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, int value)
        {
            return HarpMessage.FromInt32(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor1MoveAbsolute"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor1MoveAbsolute"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, int value)
        {
            return HarpMessage.FromInt32(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor1MoveAbsolute register.
    /// </summary>
    /// <seealso cref="Motor1MoveAbsolute"/>
    [Description("Filters and selects timestamped messages from the Motor1MoveAbsolute register.")]
    public partial class TimestampedMotor1MoveAbsolute
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor1MoveAbsolute"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor1MoveAbsolute.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor1MoveAbsolute"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<int> GetPayload(HarpMessage message)
        {
            return Motor1MoveAbsolute.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that moves motor 2 to the absolute position written in this register.
    /// </summary>
    [Description("Moves motor 2 to the absolute position written in this register.")]
    public partial class Motor2MoveAbsolute
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor2MoveAbsolute"/> register. This field is constant.
        /// </summary>
        public const int Address = 88;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor2MoveAbsolute"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.S32;

        /// <summary>
        /// Represents the length of the <see cref="Motor2MoveAbsolute"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor2MoveAbsolute"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static int GetPayload(HarpMessage message)
        {
            return message.GetPayloadInt32();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor2MoveAbsolute"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<int> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadInt32();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor2MoveAbsolute"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor2MoveAbsolute"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, int value)
        {
            return HarpMessage.FromInt32(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor2MoveAbsolute"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor2MoveAbsolute"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, int value)
        {
            return HarpMessage.FromInt32(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor2MoveAbsolute register.
    /// </summary>
    /// <seealso cref="Motor2MoveAbsolute"/>
    [Description("Filters and selects timestamped messages from the Motor2MoveAbsolute register.")]
    public partial class TimestampedMotor2MoveAbsolute
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor2MoveAbsolute"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor2MoveAbsolute.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor2MoveAbsolute"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<int> GetPayload(HarpMessage message)
        {
            return Motor2MoveAbsolute.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that moves motor 3 to the absolute position written in this register.
    /// </summary>
    [Description("Moves motor 3 to the absolute position written in this register.")]
    public partial class Motor3MoveAbsolute
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor3MoveAbsolute"/> register. This field is constant.
        /// </summary>
        public const int Address = 89;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor3MoveAbsolute"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.S32;

        /// <summary>
        /// Represents the length of the <see cref="Motor3MoveAbsolute"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor3MoveAbsolute"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static int GetPayload(HarpMessage message)
        {
            return message.GetPayloadInt32();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor3MoveAbsolute"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<int> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadInt32();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor3MoveAbsolute"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor3MoveAbsolute"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, int value)
        {
            return HarpMessage.FromInt32(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor3MoveAbsolute"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor3MoveAbsolute"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, int value)
        {
            return HarpMessage.FromInt32(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor3MoveAbsolute register.
    /// </summary>
    /// <seealso cref="Motor3MoveAbsolute"/>
    [Description("Filters and selects timestamped messages from the Motor3MoveAbsolute register.")]
    public partial class TimestampedMotor3MoveAbsolute
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor3MoveAbsolute"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor3MoveAbsolute.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor3MoveAbsolute"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<int> GetPayload(HarpMessage message)
        {
            return Motor3MoveAbsolute.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that contains the accumulated steps of all motors. Write a value to set the accumulated steps. An event will be emitted with a dispatch rate defined in AccumulatedStepsSamplingRate.
    /// </summary>
    [Description("Contains the accumulated steps of all motors. Write a value to set the accumulated steps. An event will be emitted with a dispatch rate defined in AccumulatedStepsSamplingRate.")]
    public partial class AccumulatedSteps
    {
        /// <summary>
        /// Represents the address of the <see cref="AccumulatedSteps"/> register. This field is constant.
        /// </summary>
        public const int Address = 90;

        /// <summary>
        /// Represents the payload type of the <see cref="AccumulatedSteps"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.S32;

        /// <summary>
        /// Represents the length of the <see cref="AccumulatedSteps"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 4;

        static AccumulatedStepsPayload ParsePayload(int[] payload)
        {
            AccumulatedStepsPayload result;
            result.Motor0 = payload[0];
            result.Motor1 = payload[1];
            result.Motor2 = payload[2];
            result.Motor3 = payload[3];
            return result;
        }

        static int[] FormatPayload(AccumulatedStepsPayload value)
        {
            int[] result;
            result = new int[4];
            result[0] = value.Motor0;
            result[1] = value.Motor1;
            result[2] = value.Motor2;
            result[3] = value.Motor3;
            return result;
        }

        /// <summary>
        /// Returns the payload data for <see cref="AccumulatedSteps"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static AccumulatedStepsPayload GetPayload(HarpMessage message)
        {
            return ParsePayload(message.GetPayloadArray<int>());
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="AccumulatedSteps"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<AccumulatedStepsPayload> GetTimestampedPayload(HarpMessage message)
        {
            var payload = message.GetTimestampedPayloadArray<int>();
            return Timestamped.Create(ParsePayload(payload.Value), payload.Seconds);
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="AccumulatedSteps"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="AccumulatedSteps"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, AccumulatedStepsPayload value)
        {
            return HarpMessage.FromInt32(Address, messageType, FormatPayload(value));
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="AccumulatedSteps"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="AccumulatedSteps"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, AccumulatedStepsPayload value)
        {
            return HarpMessage.FromInt32(Address, timestamp, messageType, FormatPayload(value));
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// AccumulatedSteps register.
    /// </summary>
    /// <seealso cref="AccumulatedSteps"/>
    [Description("Filters and selects timestamped messages from the AccumulatedSteps register.")]
    public partial class TimestampedAccumulatedSteps
    {
        /// <summary>
        /// Represents the address of the <see cref="AccumulatedSteps"/> register. This field is constant.
        /// </summary>
        public const int Address = AccumulatedSteps.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="AccumulatedSteps"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<AccumulatedStepsPayload> GetPayload(HarpMessage message)
        {
            return AccumulatedSteps.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that contains the accumulated number of steps of motor 0. Write a value to set the current number of accumulated steps.
    /// </summary>
    [Description("Contains the accumulated number of steps of motor 0. Write a value to set the current number of accumulated steps.")]
    public partial class Motor0AccumulatedSteps
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor0AccumulatedSteps"/> register. This field is constant.
        /// </summary>
        public const int Address = 91;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor0AccumulatedSteps"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.S32;

        /// <summary>
        /// Represents the length of the <see cref="Motor0AccumulatedSteps"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor0AccumulatedSteps"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static int GetPayload(HarpMessage message)
        {
            return message.GetPayloadInt32();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor0AccumulatedSteps"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<int> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadInt32();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor0AccumulatedSteps"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor0AccumulatedSteps"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, int value)
        {
            return HarpMessage.FromInt32(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor0AccumulatedSteps"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor0AccumulatedSteps"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, int value)
        {
            return HarpMessage.FromInt32(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor0AccumulatedSteps register.
    /// </summary>
    /// <seealso cref="Motor0AccumulatedSteps"/>
    [Description("Filters and selects timestamped messages from the Motor0AccumulatedSteps register.")]
    public partial class TimestampedMotor0AccumulatedSteps
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor0AccumulatedSteps"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor0AccumulatedSteps.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor0AccumulatedSteps"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<int> GetPayload(HarpMessage message)
        {
            return Motor0AccumulatedSteps.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that contains the accumulated number of steps of motor 1. Write a value to set the current number of accumulated steps.
    /// </summary>
    [Description("Contains the accumulated number of steps of motor 1. Write a value to set the current number of accumulated steps.")]
    public partial class Motor1AccumulatedSteps
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor1AccumulatedSteps"/> register. This field is constant.
        /// </summary>
        public const int Address = 92;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor1AccumulatedSteps"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.S32;

        /// <summary>
        /// Represents the length of the <see cref="Motor1AccumulatedSteps"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor1AccumulatedSteps"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static int GetPayload(HarpMessage message)
        {
            return message.GetPayloadInt32();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor1AccumulatedSteps"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<int> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadInt32();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor1AccumulatedSteps"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor1AccumulatedSteps"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, int value)
        {
            return HarpMessage.FromInt32(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor1AccumulatedSteps"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor1AccumulatedSteps"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, int value)
        {
            return HarpMessage.FromInt32(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor1AccumulatedSteps register.
    /// </summary>
    /// <seealso cref="Motor1AccumulatedSteps"/>
    [Description("Filters and selects timestamped messages from the Motor1AccumulatedSteps register.")]
    public partial class TimestampedMotor1AccumulatedSteps
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor1AccumulatedSteps"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor1AccumulatedSteps.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor1AccumulatedSteps"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<int> GetPayload(HarpMessage message)
        {
            return Motor1AccumulatedSteps.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that contains the accumulated number of steps of motor 2. Write a value to set the current number of accumulated steps.
    /// </summary>
    [Description("Contains the accumulated number of steps of motor 2. Write a value to set the current number of accumulated steps.")]
    public partial class Motor2AccumulatedSteps
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor2AccumulatedSteps"/> register. This field is constant.
        /// </summary>
        public const int Address = 93;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor2AccumulatedSteps"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.S32;

        /// <summary>
        /// Represents the length of the <see cref="Motor2AccumulatedSteps"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor2AccumulatedSteps"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static int GetPayload(HarpMessage message)
        {
            return message.GetPayloadInt32();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor2AccumulatedSteps"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<int> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadInt32();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor2AccumulatedSteps"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor2AccumulatedSteps"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, int value)
        {
            return HarpMessage.FromInt32(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor2AccumulatedSteps"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor2AccumulatedSteps"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, int value)
        {
            return HarpMessage.FromInt32(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor2AccumulatedSteps register.
    /// </summary>
    /// <seealso cref="Motor2AccumulatedSteps"/>
    [Description("Filters and selects timestamped messages from the Motor2AccumulatedSteps register.")]
    public partial class TimestampedMotor2AccumulatedSteps
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor2AccumulatedSteps"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor2AccumulatedSteps.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor2AccumulatedSteps"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<int> GetPayload(HarpMessage message)
        {
            return Motor2AccumulatedSteps.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that contains the accumulated number of steps of motor 3. Write a value to set the current number of accumulated steps.
    /// </summary>
    [Description("Contains the accumulated number of steps of motor 3. Write a value to set the current number of accumulated steps.")]
    public partial class Motor3AccumulatedSteps
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor3AccumulatedSteps"/> register. This field is constant.
        /// </summary>
        public const int Address = 94;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor3AccumulatedSteps"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.S32;

        /// <summary>
        /// Represents the length of the <see cref="Motor3AccumulatedSteps"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor3AccumulatedSteps"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static int GetPayload(HarpMessage message)
        {
            return message.GetPayloadInt32();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor3AccumulatedSteps"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<int> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadInt32();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor3AccumulatedSteps"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor3AccumulatedSteps"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, int value)
        {
            return HarpMessage.FromInt32(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor3AccumulatedSteps"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor3AccumulatedSteps"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, int value)
        {
            return HarpMessage.FromInt32(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor3AccumulatedSteps register.
    /// </summary>
    /// <seealso cref="Motor3AccumulatedSteps"/>
    [Description("Filters and selects timestamped messages from the Motor3AccumulatedSteps register.")]
    public partial class TimestampedMotor3AccumulatedSteps
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor3AccumulatedSteps"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor3AccumulatedSteps.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor3AccumulatedSteps"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<int> GetPayload(HarpMessage message)
        {
            return Motor3AccumulatedSteps.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that defines the limit of the accumulated steps for the positive movement of all motors. The device will not let the motors move further than this value. A value equal to 0 will disable the limits.
    /// </summary>
    [Description("Defines the limit of the accumulated steps for the positive movement of all motors. The device will not let the motors move further than this value. A value equal to 0 will disable the limits.")]
    public partial class MaxPosition
    {
        /// <summary>
        /// Represents the address of the <see cref="MaxPosition"/> register. This field is constant.
        /// </summary>
        public const int Address = 95;

        /// <summary>
        /// Represents the payload type of the <see cref="MaxPosition"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.S32;

        /// <summary>
        /// Represents the length of the <see cref="MaxPosition"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 4;

        static MaxPositionPayload ParsePayload(int[] payload)
        {
            MaxPositionPayload result;
            result.Motor0 = payload[0];
            result.Motor1 = payload[1];
            result.Motor2 = payload[2];
            result.Motor3 = payload[3];
            return result;
        }

        static int[] FormatPayload(MaxPositionPayload value)
        {
            int[] result;
            result = new int[4];
            result[0] = value.Motor0;
            result[1] = value.Motor1;
            result[2] = value.Motor2;
            result[3] = value.Motor3;
            return result;
        }

        /// <summary>
        /// Returns the payload data for <see cref="MaxPosition"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static MaxPositionPayload GetPayload(HarpMessage message)
        {
            return ParsePayload(message.GetPayloadArray<int>());
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="MaxPosition"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<MaxPositionPayload> GetTimestampedPayload(HarpMessage message)
        {
            var payload = message.GetTimestampedPayloadArray<int>();
            return Timestamped.Create(ParsePayload(payload.Value), payload.Seconds);
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="MaxPosition"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="MaxPosition"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, MaxPositionPayload value)
        {
            return HarpMessage.FromInt32(Address, messageType, FormatPayload(value));
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="MaxPosition"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="MaxPosition"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, MaxPositionPayload value)
        {
            return HarpMessage.FromInt32(Address, timestamp, messageType, FormatPayload(value));
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// MaxPosition register.
    /// </summary>
    /// <seealso cref="MaxPosition"/>
    [Description("Filters and selects timestamped messages from the MaxPosition register.")]
    public partial class TimestampedMaxPosition
    {
        /// <summary>
        /// Represents the address of the <see cref="MaxPosition"/> register. This field is constant.
        /// </summary>
        public const int Address = MaxPosition.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="MaxPosition"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<MaxPositionPayload> GetPayload(HarpMessage message)
        {
            return MaxPosition.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that specifies the limit of the accumulated steps for the positive movement of motor 0. The device will not let the motor move further than this value. A value equal to 0 disables the feature.
    /// </summary>
    [Description("Specifies the limit of the accumulated steps for the positive movement of motor 0. The device will not let the motor move further than this value. A value equal to 0 disables the feature.")]
    public partial class Motor0MaxPosition
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor0MaxPosition"/> register. This field is constant.
        /// </summary>
        public const int Address = 96;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor0MaxPosition"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.S32;

        /// <summary>
        /// Represents the length of the <see cref="Motor0MaxPosition"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor0MaxPosition"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static int GetPayload(HarpMessage message)
        {
            return message.GetPayloadInt32();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor0MaxPosition"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<int> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadInt32();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor0MaxPosition"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor0MaxPosition"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, int value)
        {
            return HarpMessage.FromInt32(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor0MaxPosition"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor0MaxPosition"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, int value)
        {
            return HarpMessage.FromInt32(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor0MaxPosition register.
    /// </summary>
    /// <seealso cref="Motor0MaxPosition"/>
    [Description("Filters and selects timestamped messages from the Motor0MaxPosition register.")]
    public partial class TimestampedMotor0MaxPosition
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor0MaxPosition"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor0MaxPosition.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor0MaxPosition"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<int> GetPayload(HarpMessage message)
        {
            return Motor0MaxPosition.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that specifies the limit of the accumulated steps for the positive movement of motor 1. The device will not let the motor move further than this value. A value equal to 0 disables the feature.
    /// </summary>
    [Description("Specifies the limit of the accumulated steps for the positive movement of motor 1. The device will not let the motor move further than this value. A value equal to 0 disables the feature.")]
    public partial class Motor1MaxPosition
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor1MaxPosition"/> register. This field is constant.
        /// </summary>
        public const int Address = 97;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor1MaxPosition"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.S32;

        /// <summary>
        /// Represents the length of the <see cref="Motor1MaxPosition"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor1MaxPosition"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static int GetPayload(HarpMessage message)
        {
            return message.GetPayloadInt32();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor1MaxPosition"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<int> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadInt32();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor1MaxPosition"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor1MaxPosition"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, int value)
        {
            return HarpMessage.FromInt32(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor1MaxPosition"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor1MaxPosition"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, int value)
        {
            return HarpMessage.FromInt32(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor1MaxPosition register.
    /// </summary>
    /// <seealso cref="Motor1MaxPosition"/>
    [Description("Filters and selects timestamped messages from the Motor1MaxPosition register.")]
    public partial class TimestampedMotor1MaxPosition
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor1MaxPosition"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor1MaxPosition.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor1MaxPosition"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<int> GetPayload(HarpMessage message)
        {
            return Motor1MaxPosition.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that specifies the limit of the accumulated steps for the positive movement of motor 2. The device will not let the motor move further than this value. A value equal to 0 disables the feature.
    /// </summary>
    [Description("Specifies the limit of the accumulated steps for the positive movement of motor 2. The device will not let the motor move further than this value. A value equal to 0 disables the feature.")]
    public partial class Motor2MaxPosition
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor2MaxPosition"/> register. This field is constant.
        /// </summary>
        public const int Address = 98;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor2MaxPosition"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.S32;

        /// <summary>
        /// Represents the length of the <see cref="Motor2MaxPosition"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor2MaxPosition"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static int GetPayload(HarpMessage message)
        {
            return message.GetPayloadInt32();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor2MaxPosition"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<int> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadInt32();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor2MaxPosition"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor2MaxPosition"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, int value)
        {
            return HarpMessage.FromInt32(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor2MaxPosition"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor2MaxPosition"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, int value)
        {
            return HarpMessage.FromInt32(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor2MaxPosition register.
    /// </summary>
    /// <seealso cref="Motor2MaxPosition"/>
    [Description("Filters and selects timestamped messages from the Motor2MaxPosition register.")]
    public partial class TimestampedMotor2MaxPosition
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor2MaxPosition"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor2MaxPosition.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor2MaxPosition"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<int> GetPayload(HarpMessage message)
        {
            return Motor2MaxPosition.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that specifies the limit of the accumulated steps for the positive movement of motor 3. The device will not let the motor move further than this value. A value equal to 0 disables the feature.
    /// </summary>
    [Description("Specifies the limit of the accumulated steps for the positive movement of motor 3. The device will not let the motor move further than this value. A value equal to 0 disables the feature.")]
    public partial class Motor3MaxPosition
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor3MaxPosition"/> register. This field is constant.
        /// </summary>
        public const int Address = 99;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor3MaxPosition"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.S32;

        /// <summary>
        /// Represents the length of the <see cref="Motor3MaxPosition"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor3MaxPosition"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static int GetPayload(HarpMessage message)
        {
            return message.GetPayloadInt32();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor3MaxPosition"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<int> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadInt32();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor3MaxPosition"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor3MaxPosition"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, int value)
        {
            return HarpMessage.FromInt32(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor3MaxPosition"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor3MaxPosition"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, int value)
        {
            return HarpMessage.FromInt32(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor3MaxPosition register.
    /// </summary>
    /// <seealso cref="Motor3MaxPosition"/>
    [Description("Filters and selects timestamped messages from the Motor3MaxPosition register.")]
    public partial class TimestampedMotor3MaxPosition
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor3MaxPosition"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor3MaxPosition.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor3MaxPosition"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<int> GetPayload(HarpMessage message)
        {
            return Motor3MaxPosition.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that defines the limit of the accumulated steps for the negative movement of all motors. The device will not let the motors move further than this value. A value equal to 0 will disable the limits.
    /// </summary>
    [Description("Defines the limit of the accumulated steps for the negative movement of all motors. The device will not let the motors move further than this value. A value equal to 0 will disable the limits.")]
    public partial class MinPosition
    {
        /// <summary>
        /// Represents the address of the <see cref="MinPosition"/> register. This field is constant.
        /// </summary>
        public const int Address = 100;

        /// <summary>
        /// Represents the payload type of the <see cref="MinPosition"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.S32;

        /// <summary>
        /// Represents the length of the <see cref="MinPosition"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 4;

        static MinPositionPayload ParsePayload(int[] payload)
        {
            MinPositionPayload result;
            result.Motor0 = payload[0];
            result.Motor1 = payload[1];
            result.Motor2 = payload[2];
            result.Motor3 = payload[3];
            return result;
        }

        static int[] FormatPayload(MinPositionPayload value)
        {
            int[] result;
            result = new int[4];
            result[0] = value.Motor0;
            result[1] = value.Motor1;
            result[2] = value.Motor2;
            result[3] = value.Motor3;
            return result;
        }

        /// <summary>
        /// Returns the payload data for <see cref="MinPosition"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static MinPositionPayload GetPayload(HarpMessage message)
        {
            return ParsePayload(message.GetPayloadArray<int>());
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="MinPosition"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<MinPositionPayload> GetTimestampedPayload(HarpMessage message)
        {
            var payload = message.GetTimestampedPayloadArray<int>();
            return Timestamped.Create(ParsePayload(payload.Value), payload.Seconds);
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="MinPosition"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="MinPosition"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, MinPositionPayload value)
        {
            return HarpMessage.FromInt32(Address, messageType, FormatPayload(value));
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="MinPosition"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="MinPosition"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, MinPositionPayload value)
        {
            return HarpMessage.FromInt32(Address, timestamp, messageType, FormatPayload(value));
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// MinPosition register.
    /// </summary>
    /// <seealso cref="MinPosition"/>
    [Description("Filters and selects timestamped messages from the MinPosition register.")]
    public partial class TimestampedMinPosition
    {
        /// <summary>
        /// Represents the address of the <see cref="MinPosition"/> register. This field is constant.
        /// </summary>
        public const int Address = MinPosition.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="MinPosition"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<MinPositionPayload> GetPayload(HarpMessage message)
        {
            return MinPosition.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that specifies the limit of the accumulated steps for the negative movement of motor 0. The device will not let the motor move further than this value. A value equal to 0 disables the feature.
    /// </summary>
    [Description("Specifies the limit of the accumulated steps for the negative movement of motor 0. The device will not let the motor move further than this value. A value equal to 0 disables the feature.")]
    public partial class Motor0MinPosition
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor0MinPosition"/> register. This field is constant.
        /// </summary>
        public const int Address = 101;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor0MinPosition"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.S32;

        /// <summary>
        /// Represents the length of the <see cref="Motor0MinPosition"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor0MinPosition"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static int GetPayload(HarpMessage message)
        {
            return message.GetPayloadInt32();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor0MinPosition"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<int> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadInt32();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor0MinPosition"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor0MinPosition"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, int value)
        {
            return HarpMessage.FromInt32(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor0MinPosition"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor0MinPosition"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, int value)
        {
            return HarpMessage.FromInt32(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor0MinPosition register.
    /// </summary>
    /// <seealso cref="Motor0MinPosition"/>
    [Description("Filters and selects timestamped messages from the Motor0MinPosition register.")]
    public partial class TimestampedMotor0MinPosition
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor0MinPosition"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor0MinPosition.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor0MinPosition"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<int> GetPayload(HarpMessage message)
        {
            return Motor0MinPosition.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that specifies the limit of the accumulated steps for the negative movement of motor 1. The device will not let the motor move further than this value. A value equal to 0 disables the feature.
    /// </summary>
    [Description("Specifies the limit of the accumulated steps for the negative movement of motor 1. The device will not let the motor move further than this value. A value equal to 0 disables the feature.")]
    public partial class Motor1MinPosition
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor1MinPosition"/> register. This field is constant.
        /// </summary>
        public const int Address = 102;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor1MinPosition"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.S32;

        /// <summary>
        /// Represents the length of the <see cref="Motor1MinPosition"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor1MinPosition"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static int GetPayload(HarpMessage message)
        {
            return message.GetPayloadInt32();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor1MinPosition"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<int> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadInt32();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor1MinPosition"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor1MinPosition"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, int value)
        {
            return HarpMessage.FromInt32(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor1MinPosition"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor1MinPosition"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, int value)
        {
            return HarpMessage.FromInt32(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor1MinPosition register.
    /// </summary>
    /// <seealso cref="Motor1MinPosition"/>
    [Description("Filters and selects timestamped messages from the Motor1MinPosition register.")]
    public partial class TimestampedMotor1MinPosition
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor1MinPosition"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor1MinPosition.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor1MinPosition"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<int> GetPayload(HarpMessage message)
        {
            return Motor1MinPosition.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that specifies the limit of the accumulated steps for the negative movement of motor 2. The device will not let the motor move further than this value. A value equal to 0 disables the feature.
    /// </summary>
    [Description("Specifies the limit of the accumulated steps for the negative movement of motor 2. The device will not let the motor move further than this value. A value equal to 0 disables the feature.")]
    public partial class Motor2MinPosition
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor2MinPosition"/> register. This field is constant.
        /// </summary>
        public const int Address = 103;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor2MinPosition"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.S32;

        /// <summary>
        /// Represents the length of the <see cref="Motor2MinPosition"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor2MinPosition"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static int GetPayload(HarpMessage message)
        {
            return message.GetPayloadInt32();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor2MinPosition"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<int> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadInt32();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor2MinPosition"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor2MinPosition"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, int value)
        {
            return HarpMessage.FromInt32(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor2MinPosition"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor2MinPosition"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, int value)
        {
            return HarpMessage.FromInt32(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor2MinPosition register.
    /// </summary>
    /// <seealso cref="Motor2MinPosition"/>
    [Description("Filters and selects timestamped messages from the Motor2MinPosition register.")]
    public partial class TimestampedMotor2MinPosition
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor2MinPosition"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor2MinPosition.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor2MinPosition"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<int> GetPayload(HarpMessage message)
        {
            return Motor2MinPosition.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that specifies the limit of the accumulated steps for the negative movement of motor 3. The device will not let the motor move further than this value. A value equal to 0 disables the feature.
    /// </summary>
    [Description("Specifies the limit of the accumulated steps for the negative movement of motor 3. The device will not let the motor move further than this value. A value equal to 0 disables the feature.")]
    public partial class Motor3MinPosition
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor3MinPosition"/> register. This field is constant.
        /// </summary>
        public const int Address = 104;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor3MinPosition"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.S32;

        /// <summary>
        /// Represents the length of the <see cref="Motor3MinPosition"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor3MinPosition"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static int GetPayload(HarpMessage message)
        {
            return message.GetPayloadInt32();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor3MinPosition"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<int> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadInt32();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor3MinPosition"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor3MinPosition"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, int value)
        {
            return HarpMessage.FromInt32(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor3MinPosition"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor3MinPosition"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, int value)
        {
            return HarpMessage.FromInt32(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor3MinPosition register.
    /// </summary>
    /// <seealso cref="Motor3MinPosition"/>
    [Description("Filters and selects timestamped messages from the Motor3MinPosition register.")]
    public partial class TimestampedMotor3MinPosition
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor3MinPosition"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor3MinPosition.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor3MinPosition"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<int> GetPayload(HarpMessage message)
        {
            return Motor3MinPosition.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that runs all motors continuously at the step interval (us) given by this array, without acceleration ramp; the sign gives the direction and 0 stops. Since firmware 1.0 speed changes and stops take effect within 1 ms, a direction change stops the motor before reversing, travel limits are honoured, and the write is refused if the pulse rates of all moving motors would exceed the CPU budget.
    /// </summary>
    [Description("Runs all motors continuously at the step interval (us) given by this array, without acceleration ramp; the sign gives the direction and 0 stops. Since firmware 1.0 speed changes and stops take effect within 1 ms, a direction change stops the motor before reversing, travel limits are honoured, and the write is refused if the pulse rates of all moving motors would exceed the CPU budget.")]
    public partial class StepRelative
    {
        /// <summary>
        /// Represents the address of the <see cref="StepRelative"/> register. This field is constant.
        /// </summary>
        public const int Address = 105;

        /// <summary>
        /// Represents the payload type of the <see cref="StepRelative"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.S32;

        /// <summary>
        /// Represents the length of the <see cref="StepRelative"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 4;

        static StepRelativePayload ParsePayload(int[] payload)
        {
            StepRelativePayload result;
            result.Motor0 = payload[0];
            result.Motor1 = payload[1];
            result.Motor2 = payload[2];
            result.Motor3 = payload[3];
            return result;
        }

        static int[] FormatPayload(StepRelativePayload value)
        {
            int[] result;
            result = new int[4];
            result[0] = value.Motor0;
            result[1] = value.Motor1;
            result[2] = value.Motor2;
            result[3] = value.Motor3;
            return result;
        }

        /// <summary>
        /// Returns the payload data for <see cref="StepRelative"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static StepRelativePayload GetPayload(HarpMessage message)
        {
            return ParsePayload(message.GetPayloadArray<int>());
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="StepRelative"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<StepRelativePayload> GetTimestampedPayload(HarpMessage message)
        {
            var payload = message.GetTimestampedPayloadArray<int>();
            return Timestamped.Create(ParsePayload(payload.Value), payload.Seconds);
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="StepRelative"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="StepRelative"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, StepRelativePayload value)
        {
            return HarpMessage.FromInt32(Address, messageType, FormatPayload(value));
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="StepRelative"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="StepRelative"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, StepRelativePayload value)
        {
            return HarpMessage.FromInt32(Address, timestamp, messageType, FormatPayload(value));
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// StepRelative register.
    /// </summary>
    /// <seealso cref="StepRelative"/>
    [Description("Filters and selects timestamped messages from the StepRelative register.")]
    public partial class TimestampedStepRelative
    {
        /// <summary>
        /// Represents the address of the <see cref="StepRelative"/> register. This field is constant.
        /// </summary>
        public const int Address = StepRelative.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="StepRelative"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<StepRelativePayload> GetPayload(HarpMessage message)
        {
            return StepRelative.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that runs motor 0 continuously at the step interval (us) given by this register, without acceleration ramp. The sign gives the direction and 0 stops. See StepRelative for the firmware 1.0 behaviour.
    /// </summary>
    [Description("Runs motor 0 continuously at the step interval (us) given by this register, without acceleration ramp. The sign gives the direction and 0 stops. See StepRelative for the firmware 1.0 behaviour.")]
    public partial class Motor0StepRelative
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor0StepRelative"/> register. This field is constant.
        /// </summary>
        public const int Address = 106;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor0StepRelative"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.S32;

        /// <summary>
        /// Represents the length of the <see cref="Motor0StepRelative"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor0StepRelative"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static int GetPayload(HarpMessage message)
        {
            return message.GetPayloadInt32();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor0StepRelative"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<int> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadInt32();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor0StepRelative"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor0StepRelative"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, int value)
        {
            return HarpMessage.FromInt32(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor0StepRelative"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor0StepRelative"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, int value)
        {
            return HarpMessage.FromInt32(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor0StepRelative register.
    /// </summary>
    /// <seealso cref="Motor0StepRelative"/>
    [Description("Filters and selects timestamped messages from the Motor0StepRelative register.")]
    public partial class TimestampedMotor0StepRelative
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor0StepRelative"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor0StepRelative.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor0StepRelative"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<int> GetPayload(HarpMessage message)
        {
            return Motor0StepRelative.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that runs motor 1 continuously at the step interval (us) given by this register, without acceleration ramp. The sign gives the direction and 0 stops. See StepRelative for the firmware 1.0 behaviour.
    /// </summary>
    [Description("Runs motor 1 continuously at the step interval (us) given by this register, without acceleration ramp. The sign gives the direction and 0 stops. See StepRelative for the firmware 1.0 behaviour.")]
    public partial class Motor1StepRelative
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor1StepRelative"/> register. This field is constant.
        /// </summary>
        public const int Address = 107;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor1StepRelative"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.S32;

        /// <summary>
        /// Represents the length of the <see cref="Motor1StepRelative"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor1StepRelative"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static int GetPayload(HarpMessage message)
        {
            return message.GetPayloadInt32();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor1StepRelative"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<int> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadInt32();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor1StepRelative"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor1StepRelative"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, int value)
        {
            return HarpMessage.FromInt32(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor1StepRelative"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor1StepRelative"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, int value)
        {
            return HarpMessage.FromInt32(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor1StepRelative register.
    /// </summary>
    /// <seealso cref="Motor1StepRelative"/>
    [Description("Filters and selects timestamped messages from the Motor1StepRelative register.")]
    public partial class TimestampedMotor1StepRelative
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor1StepRelative"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor1StepRelative.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor1StepRelative"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<int> GetPayload(HarpMessage message)
        {
            return Motor1StepRelative.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that runs motor 2 continuously at the step interval (us) given by this register, without acceleration ramp. The sign gives the direction and 0 stops. See StepRelative for the firmware 1.0 behaviour.
    /// </summary>
    [Description("Runs motor 2 continuously at the step interval (us) given by this register, without acceleration ramp. The sign gives the direction and 0 stops. See StepRelative for the firmware 1.0 behaviour.")]
    public partial class Motor2StepRelative
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor2StepRelative"/> register. This field is constant.
        /// </summary>
        public const int Address = 108;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor2StepRelative"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.S32;

        /// <summary>
        /// Represents the length of the <see cref="Motor2StepRelative"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor2StepRelative"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static int GetPayload(HarpMessage message)
        {
            return message.GetPayloadInt32();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor2StepRelative"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<int> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadInt32();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor2StepRelative"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor2StepRelative"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, int value)
        {
            return HarpMessage.FromInt32(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor2StepRelative"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor2StepRelative"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, int value)
        {
            return HarpMessage.FromInt32(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor2StepRelative register.
    /// </summary>
    /// <seealso cref="Motor2StepRelative"/>
    [Description("Filters and selects timestamped messages from the Motor2StepRelative register.")]
    public partial class TimestampedMotor2StepRelative
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor2StepRelative"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor2StepRelative.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor2StepRelative"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<int> GetPayload(HarpMessage message)
        {
            return Motor2StepRelative.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that runs motor 3 continuously at the step interval (us) given by this register, without acceleration ramp. The sign gives the direction and 0 stops. See StepRelative for the firmware 1.0 behaviour.
    /// </summary>
    [Description("Runs motor 3 continuously at the step interval (us) given by this register, without acceleration ramp. The sign gives the direction and 0 stops. See StepRelative for the firmware 1.0 behaviour.")]
    public partial class Motor3StepRelative
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor3StepRelative"/> register. This field is constant.
        /// </summary>
        public const int Address = 109;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor3StepRelative"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.S32;

        /// <summary>
        /// Represents the length of the <see cref="Motor3StepRelative"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor3StepRelative"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static int GetPayload(HarpMessage message)
        {
            return message.GetPayloadInt32();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor3StepRelative"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<int> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadInt32();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor3StepRelative"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor3StepRelative"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, int value)
        {
            return HarpMessage.FromInt32(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor3StepRelative"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor3StepRelative"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, int value)
        {
            return HarpMessage.FromInt32(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor3StepRelative register.
    /// </summary>
    /// <seealso cref="Motor3StepRelative"/>
    [Description("Filters and selects timestamped messages from the Motor3StepRelative register.")]
    public partial class TimestampedMotor3StepRelative
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor3StepRelative"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor3StepRelative.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor3StepRelative"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<int> GetPayload(HarpMessage message)
        {
            return Motor3StepRelative.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that stops the motors selected in the bit-mask immediately.
    /// </summary>
    [Description("Stops the motors selected in the bit-mask immediately.")]
    public partial class StopMotors
    {
        /// <summary>
        /// Represents the address of the <see cref="StopMotors"/> register. This field is constant.
        /// </summary>
        public const int Address = 110;

        /// <summary>
        /// Represents the payload type of the <see cref="StopMotors"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="StopMotors"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="StopMotors"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static StepperMotors GetPayload(HarpMessage message)
        {
            return (StepperMotors)message.GetPayloadByte();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="StopMotors"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<StepperMotors> GetTimestampedPayload(HarpMessage message)
        {
            var payload = message.GetTimestampedPayloadByte();
            return Timestamped.Create((StepperMotors)payload.Value, payload.Seconds);
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="StopMotors"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="StopMotors"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, StepperMotors value)
        {
            return HarpMessage.FromByte(Address, messageType, (byte)value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="StopMotors"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="StopMotors"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, StepperMotors value)
        {
            return HarpMessage.FromByte(Address, timestamp, messageType, (byte)value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// StopMotors register.
    /// </summary>
    /// <seealso cref="StopMotors"/>
    [Description("Filters and selects timestamped messages from the StopMotors register.")]
    public partial class TimestampedStopMotors
    {
        /// <summary>
        /// Represents the address of the <see cref="StopMotors"/> register. This field is constant.
        /// </summary>
        public const int Address = StopMotors.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="StopMotors"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<StepperMotors> GetPayload(HarpMessage message)
        {
            return StopMotors.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that resets the internal motor driver which also clears any eventual error (not implemented).
    /// </summary>
    [Description("Resets the internal motor driver which also clears any eventual error (not implemented).")]
    internal partial class ResetMotors
    {
        /// <summary>
        /// Represents the address of the <see cref="ResetMotors"/> register. This field is constant.
        /// </summary>
        public const int Address = 111;

        /// <summary>
        /// Represents the payload type of the <see cref="ResetMotors"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="ResetMotors"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;
    }

    /// <summary>
    /// Represents a register that resets the encoder.
    /// </summary>
    [Description("Resets the encoder.")]
    public partial class ResetEncoders
    {
        /// <summary>
        /// Represents the address of the <see cref="ResetEncoders"/> register. This field is constant.
        /// </summary>
        public const int Address = 112;

        /// <summary>
        /// Represents the payload type of the <see cref="ResetEncoders"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="ResetEncoders"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="ResetEncoders"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static QuadratureEncoders GetPayload(HarpMessage message)
        {
            return (QuadratureEncoders)message.GetPayloadByte();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="ResetEncoders"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<QuadratureEncoders> GetTimestampedPayload(HarpMessage message)
        {
            var payload = message.GetTimestampedPayloadByte();
            return Timestamped.Create((QuadratureEncoders)payload.Value, payload.Seconds);
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="ResetEncoders"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="ResetEncoders"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, QuadratureEncoders value)
        {
            return HarpMessage.FromByte(Address, messageType, (byte)value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="ResetEncoders"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="ResetEncoders"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, QuadratureEncoders value)
        {
            return HarpMessage.FromByte(Address, timestamp, messageType, (byte)value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// ResetEncoders register.
    /// </summary>
    /// <seealso cref="ResetEncoders"/>
    [Description("Filters and selects timestamped messages from the ResetEncoders register.")]
    public partial class TimestampedResetEncoders
    {
        /// <summary>
        /// Represents the address of the <see cref="ResetEncoders"/> register. This field is constant.
        /// </summary>
        public const int Address = ResetEncoders.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="ResetEncoders"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<QuadratureEncoders> GetPayload(HarpMessage message)
        {
            return ResetEncoders.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that contains the CFG configuration pins of the TMC2210 driver that controls motor 0.
    /// </summary>
    [Description("Contains the CFG configuration pins of the TMC2210 driver that controls motor 0.")]
    internal partial class Reserved0
    {
        /// <summary>
        /// Represents the address of the <see cref="Reserved0"/> register. This field is constant.
        /// </summary>
        public const int Address = 113;

        /// <summary>
        /// Represents the payload type of the <see cref="Reserved0"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="Reserved0"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;
    }

    /// <summary>
    /// Represents a register that contains the CFG configuration pins of the TMC2210 driver that controls motor 1.
    /// </summary>
    [Description("Contains the CFG configuration pins of the TMC2210 driver that controls motor 1.")]
    internal partial class Reserved1
    {
        /// <summary>
        /// Represents the address of the <see cref="Reserved1"/> register. This field is constant.
        /// </summary>
        public const int Address = 114;

        /// <summary>
        /// Represents the payload type of the <see cref="Reserved1"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="Reserved1"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;
    }

    /// <summary>
    /// Represents a register that contains the CFG configuration pins of the TMC2210 driver that controls motor 2.
    /// </summary>
    [Description("Contains the CFG configuration pins of the TMC2210 driver that controls motor 2.")]
    internal partial class Reserved2
    {
        /// <summary>
        /// Represents the address of the <see cref="Reserved2"/> register. This field is constant.
        /// </summary>
        public const int Address = 115;

        /// <summary>
        /// Represents the payload type of the <see cref="Reserved2"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="Reserved2"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;
    }

    /// <summary>
    /// Represents a register that contains the CFG configuration pins of the TMC2210 driver that controls motor 3.
    /// </summary>
    [Description("Contains the CFG configuration pins of the TMC2210 driver that controls motor 3.")]
    internal partial class Reserved3
    {
        /// <summary>
        /// Represents the address of the <see cref="Reserved3"/> register. This field is constant.
        /// </summary>
        public const int Address = 116;

        /// <summary>
        /// Represents the payload type of the <see cref="Reserved3"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="Reserved3"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;
    }

    /// <summary>
    /// Represents a register that contains the raw data of the digital potentiometer that controls current limit of motor 0.
    /// </summary>
    [Description("Contains the raw data of the digital potentiometer that controls current limit of motor 0.")]
    internal partial class Reserved4
    {
        /// <summary>
        /// Represents the address of the <see cref="Reserved4"/> register. This field is constant.
        /// </summary>
        public const int Address = 117;

        /// <summary>
        /// Represents the payload type of the <see cref="Reserved4"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="Reserved4"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;
    }

    /// <summary>
    /// Represents a register that contains the raw data of the digital potentiometer that controls current limit of motor 1.
    /// </summary>
    [Description("Contains the raw data of the digital potentiometer that controls current limit of motor 1.")]
    internal partial class Reserved5
    {
        /// <summary>
        /// Represents the address of the <see cref="Reserved5"/> register. This field is constant.
        /// </summary>
        public const int Address = 118;

        /// <summary>
        /// Represents the payload type of the <see cref="Reserved5"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="Reserved5"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;
    }

    /// <summary>
    /// Represents a register that contains the raw data of the digital potentiometer that controls current limit of motor 2.
    /// </summary>
    [Description("Contains the raw data of the digital potentiometer that controls current limit of motor 2.")]
    internal partial class Reserved6
    {
        /// <summary>
        /// Represents the address of the <see cref="Reserved6"/> register. This field is constant.
        /// </summary>
        public const int Address = 119;

        /// <summary>
        /// Represents the payload type of the <see cref="Reserved6"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="Reserved6"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;
    }

    /// <summary>
    /// Represents a register that contains the raw data of the digital potentiometer that controls current limit of motor 3.
    /// </summary>
    [Description("Contains the raw data of the digital potentiometer that controls current limit of motor 3.")]
    internal partial class Reserved7
    {
        /// <summary>
        /// Represents the address of the <see cref="Reserved7"/> register. This field is constant.
        /// </summary>
        public const int Address = 120;

        /// <summary>
        /// Represents the payload type of the <see cref="Reserved7"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="Reserved7"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;
    }

    /// <summary>
    /// Represents a register that reserved register.
    /// </summary>
    [Description("Reserved register.")]
    internal partial class Reserved8
    {
        /// <summary>
        /// Represents the address of the <see cref="Reserved8"/> register. This field is constant.
        /// </summary>
        public const int Address = 121;

        /// <summary>
        /// Represents the payload type of the <see cref="Reserved8"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="Reserved8"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;
    }

    /// <summary>
    /// Represents a register that reserved register.
    /// </summary>
    [Description("Reserved register.")]
    internal partial class Reserved9
    {
        /// <summary>
        /// Represents the address of the <see cref="Reserved9"/> register. This field is constant.
        /// </summary>
        public const int Address = 122;

        /// <summary>
        /// Represents the payload type of the <see cref="Reserved9"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="Reserved9"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;
    }

    /// <summary>
    /// Represents a register that reserved register.
    /// </summary>
    [Description("Reserved register.")]
    internal partial class Reserved10
    {
        /// <summary>
        /// Represents the address of the <see cref="Reserved10"/> register. This field is constant.
        /// </summary>
        public const int Address = 123;

        /// <summary>
        /// Represents the payload type of the <see cref="Reserved10"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="Reserved10"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;
    }

    /// <summary>
    /// Represents a register that reserved register.
    /// </summary>
    [Description("Reserved register.")]
    internal partial class Reserved11
    {
        /// <summary>
        /// Represents the address of the <see cref="Reserved11"/> register. This field is constant.
        /// </summary>
        public const int Address = 124;

        /// <summary>
        /// Represents the payload type of the <see cref="Reserved11"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="Reserved11"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;
    }

    /// <summary>
    /// Represents a register that reserved register.
    /// </summary>
    [Description("Reserved register.")]
    internal partial class Reserved12
    {
        /// <summary>
        /// Represents the address of the <see cref="Reserved12"/> register. This field is constant.
        /// </summary>
        public const int Address = 125;

        /// <summary>
        /// Represents the payload type of the <see cref="Reserved12"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="Reserved12"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;
    }

    /// <summary>
    /// Represents a register that reserved register.
    /// </summary>
    [Description("Reserved register.")]
    internal partial class Reserved13
    {
        /// <summary>
        /// Represents the address of the <see cref="Reserved13"/> register. This field is constant.
        /// </summary>
        public const int Address = 126;

        /// <summary>
        /// Represents the payload type of the <see cref="Reserved13"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="Reserved13"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;
    }

    /// <summary>
    /// Represents a register that reserved register.
    /// </summary>
    [Description("Reserved register.")]
    internal partial class Reserved14
    {
        /// <summary>
        /// Represents the address of the <see cref="Reserved14"/> register. This field is constant.
        /// </summary>
        public const int Address = 127;

        /// <summary>
        /// Represents the payload type of the <see cref="Reserved14"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="Reserved14"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;
    }

    /// <summary>
    /// Represents a register that reserved register.
    /// </summary>
    [Description("Reserved register.")]
    internal partial class Reserved15
    {
        /// <summary>
        /// Represents the address of the <see cref="Reserved15"/> register. This field is constant.
        /// </summary>
        public const int Address = 128;

        /// <summary>
        /// Represents the payload type of the <see cref="Reserved15"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="Reserved15"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;
    }

    /// <summary>
    /// Represents a register that reserved register.
    /// </summary>
    [Description("Reserved register.")]
    internal partial class Reserved16
    {
        /// <summary>
        /// Represents the address of the <see cref="Reserved16"/> register. This field is constant.
        /// </summary>
        public const int Address = 129;

        /// <summary>
        /// Represents the payload type of the <see cref="Reserved16"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="Reserved16"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;
    }

    /// <summary>
    /// Represents a register that triggers a quick movement on motors 1 and/or 2 using the Quick* settings. Since firmware 1.0 this runs the same trapezoidal engine as MoveRelative; the write is refused if the move would exceed the CPU budget (see Motor0Acceleration).
    /// </summary>
    [Description("Triggers a quick movement on motors 1 and/or 2 using the Quick* settings. Since firmware 1.0 this runs the same trapezoidal engine as MoveRelative; the write is refused if the move would exceed the CPU budget (see Motor0Acceleration).")]
    public partial class TriggerQuickMovement
    {
        /// <summary>
        /// Represents the address of the <see cref="TriggerQuickMovement"/> register. This field is constant.
        /// </summary>
        public const int Address = 130;

        /// <summary>
        /// Represents the payload type of the <see cref="TriggerQuickMovement"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="TriggerQuickMovement"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="TriggerQuickMovement"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static StepperMotors GetPayload(HarpMessage message)
        {
            return (StepperMotors)message.GetPayloadByte();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="TriggerQuickMovement"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<StepperMotors> GetTimestampedPayload(HarpMessage message)
        {
            var payload = message.GetTimestampedPayloadByte();
            return Timestamped.Create((StepperMotors)payload.Value, payload.Seconds);
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="TriggerQuickMovement"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="TriggerQuickMovement"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, StepperMotors value)
        {
            return HarpMessage.FromByte(Address, messageType, (byte)value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="TriggerQuickMovement"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="TriggerQuickMovement"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, StepperMotors value)
        {
            return HarpMessage.FromByte(Address, timestamp, messageType, (byte)value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// TriggerQuickMovement register.
    /// </summary>
    /// <seealso cref="TriggerQuickMovement"/>
    [Description("Filters and selects timestamped messages from the TriggerQuickMovement register.")]
    public partial class TimestampedTriggerQuickMovement
    {
        /// <summary>
        /// Represents the address of the <see cref="TriggerQuickMovement"/> register. This field is constant.
        /// </summary>
        public const int Address = TriggerQuickMovement.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="TriggerQuickMovement"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<StepperMotors> GetPayload(HarpMessage message)
        {
            return TriggerQuickMovement.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that sets the distance travelled per pulse, in micrometers, for quick movements of motor 1 (e.g. 1.25 for 8 microsteps on a 2 mm lead).
    /// </summary>
    [Description("Sets the distance travelled per pulse, in micrometers, for quick movements of motor 1 (e.g. 1.25 for 8 microsteps on a 2 mm lead).")]
    public partial class Motor1QuickMovementPulseDistance
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor1QuickMovementPulseDistance"/> register. This field is constant.
        /// </summary>
        public const int Address = 131;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor1QuickMovementPulseDistance"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.Float;

        /// <summary>
        /// Represents the length of the <see cref="Motor1QuickMovementPulseDistance"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor1QuickMovementPulseDistance"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static float GetPayload(HarpMessage message)
        {
            return message.GetPayloadSingle();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor1QuickMovementPulseDistance"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<float> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadSingle();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor1QuickMovementPulseDistance"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor1QuickMovementPulseDistance"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, float value)
        {
            return HarpMessage.FromSingle(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor1QuickMovementPulseDistance"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor1QuickMovementPulseDistance"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, float value)
        {
            return HarpMessage.FromSingle(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor1QuickMovementPulseDistance register.
    /// </summary>
    /// <seealso cref="Motor1QuickMovementPulseDistance"/>
    [Description("Filters and selects timestamped messages from the Motor1QuickMovementPulseDistance register.")]
    public partial class TimestampedMotor1QuickMovementPulseDistance
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor1QuickMovementPulseDistance"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor1QuickMovementPulseDistance.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor1QuickMovementPulseDistance"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<float> GetPayload(HarpMessage message)
        {
            return Motor1QuickMovementPulseDistance.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that sets the distance travelled per pulse, in micrometers, for quick movements of motor 2.
    /// </summary>
    [Description("Sets the distance travelled per pulse, in micrometers, for quick movements of motor 2.")]
    public partial class Motor2QuickMovementPulseDistance
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor2QuickMovementPulseDistance"/> register. This field is constant.
        /// </summary>
        public const int Address = 132;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor2QuickMovementPulseDistance"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.Float;

        /// <summary>
        /// Represents the length of the <see cref="Motor2QuickMovementPulseDistance"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor2QuickMovementPulseDistance"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static float GetPayload(HarpMessage message)
        {
            return message.GetPayloadSingle();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor2QuickMovementPulseDistance"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<float> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadSingle();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor2QuickMovementPulseDistance"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor2QuickMovementPulseDistance"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, float value)
        {
            return HarpMessage.FromSingle(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor2QuickMovementPulseDistance"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor2QuickMovementPulseDistance"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, float value)
        {
            return HarpMessage.FromSingle(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor2QuickMovementPulseDistance register.
    /// </summary>
    /// <seealso cref="Motor2QuickMovementPulseDistance"/>
    [Description("Filters and selects timestamped messages from the Motor2QuickMovementPulseDistance register.")]
    public partial class TimestampedMotor2QuickMovementPulseDistance
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor2QuickMovementPulseDistance"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor2QuickMovementPulseDistance.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor2QuickMovementPulseDistance"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<float> GetPayload(HarpMessage message)
        {
            return Motor2QuickMovementPulseDistance.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that sets the target speed for a quick movement, in millimeters per second, for the Motor 1.
    /// </summary>
    [Description("Sets the target speed for a quick movement, in millimeters per second, for the Motor 1.")]
    public partial class Motor1QuickMovementNominalSpeed
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor1QuickMovementNominalSpeed"/> register. This field is constant.
        /// </summary>
        public const int Address = 133;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor1QuickMovementNominalSpeed"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.Float;

        /// <summary>
        /// Represents the length of the <see cref="Motor1QuickMovementNominalSpeed"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor1QuickMovementNominalSpeed"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static float GetPayload(HarpMessage message)
        {
            return message.GetPayloadSingle();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor1QuickMovementNominalSpeed"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<float> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadSingle();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor1QuickMovementNominalSpeed"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor1QuickMovementNominalSpeed"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, float value)
        {
            return HarpMessage.FromSingle(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor1QuickMovementNominalSpeed"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor1QuickMovementNominalSpeed"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, float value)
        {
            return HarpMessage.FromSingle(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor1QuickMovementNominalSpeed register.
    /// </summary>
    /// <seealso cref="Motor1QuickMovementNominalSpeed"/>
    [Description("Filters and selects timestamped messages from the Motor1QuickMovementNominalSpeed register.")]
    public partial class TimestampedMotor1QuickMovementNominalSpeed
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor1QuickMovementNominalSpeed"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor1QuickMovementNominalSpeed.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor1QuickMovementNominalSpeed"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<float> GetPayload(HarpMessage message)
        {
            return Motor1QuickMovementNominalSpeed.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that sets the target speed for a quick movement, in millimeters per second, for the Motor 2.
    /// </summary>
    [Description("Sets the target speed for a quick movement, in millimeters per second, for the Motor 2.")]
    public partial class Motor2QuickMovementNominalSpeed
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor2QuickMovementNominalSpeed"/> register. This field is constant.
        /// </summary>
        public const int Address = 134;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor2QuickMovementNominalSpeed"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.Float;

        /// <summary>
        /// Represents the length of the <see cref="Motor2QuickMovementNominalSpeed"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor2QuickMovementNominalSpeed"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static float GetPayload(HarpMessage message)
        {
            return message.GetPayloadSingle();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor2QuickMovementNominalSpeed"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<float> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadSingle();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor2QuickMovementNominalSpeed"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor2QuickMovementNominalSpeed"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, float value)
        {
            return HarpMessage.FromSingle(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor2QuickMovementNominalSpeed"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor2QuickMovementNominalSpeed"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, float value)
        {
            return HarpMessage.FromSingle(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor2QuickMovementNominalSpeed register.
    /// </summary>
    /// <seealso cref="Motor2QuickMovementNominalSpeed"/>
    [Description("Filters and selects timestamped messages from the Motor2QuickMovementNominalSpeed register.")]
    public partial class TimestampedMotor2QuickMovementNominalSpeed
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor2QuickMovementNominalSpeed"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor2QuickMovementNominalSpeed.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor2QuickMovementNominalSpeed"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<float> GetPayload(HarpMessage message)
        {
            return Motor2QuickMovementNominalSpeed.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that sets the initial speed for a quick movement, in millimeters per second, for the Motor 1.
    /// </summary>
    [Description("Sets the initial speed for a quick movement, in millimeters per second, for the Motor 1.")]
    public partial class Motor1QuickMovementInitialSpeed
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor1QuickMovementInitialSpeed"/> register. This field is constant.
        /// </summary>
        public const int Address = 135;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor1QuickMovementInitialSpeed"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.Float;

        /// <summary>
        /// Represents the length of the <see cref="Motor1QuickMovementInitialSpeed"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor1QuickMovementInitialSpeed"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static float GetPayload(HarpMessage message)
        {
            return message.GetPayloadSingle();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor1QuickMovementInitialSpeed"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<float> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadSingle();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor1QuickMovementInitialSpeed"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor1QuickMovementInitialSpeed"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, float value)
        {
            return HarpMessage.FromSingle(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor1QuickMovementInitialSpeed"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor1QuickMovementInitialSpeed"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, float value)
        {
            return HarpMessage.FromSingle(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor1QuickMovementInitialSpeed register.
    /// </summary>
    /// <seealso cref="Motor1QuickMovementInitialSpeed"/>
    [Description("Filters and selects timestamped messages from the Motor1QuickMovementInitialSpeed register.")]
    public partial class TimestampedMotor1QuickMovementInitialSpeed
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor1QuickMovementInitialSpeed"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor1QuickMovementInitialSpeed.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor1QuickMovementInitialSpeed"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<float> GetPayload(HarpMessage message)
        {
            return Motor1QuickMovementInitialSpeed.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that sets the initial speed for a quick movement, in millimeters per second, for the Motor 2.
    /// </summary>
    [Description("Sets the initial speed for a quick movement, in millimeters per second, for the Motor 2.")]
    public partial class Motor2QuickMovementInitialSpeed
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor2QuickMovementInitialSpeed"/> register. This field is constant.
        /// </summary>
        public const int Address = 136;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor2QuickMovementInitialSpeed"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.Float;

        /// <summary>
        /// Represents the length of the <see cref="Motor2QuickMovementInitialSpeed"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor2QuickMovementInitialSpeed"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static float GetPayload(HarpMessage message)
        {
            return message.GetPayloadSingle();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor2QuickMovementInitialSpeed"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<float> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadSingle();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor2QuickMovementInitialSpeed"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor2QuickMovementInitialSpeed"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, float value)
        {
            return HarpMessage.FromSingle(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor2QuickMovementInitialSpeed"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor2QuickMovementInitialSpeed"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, float value)
        {
            return HarpMessage.FromSingle(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor2QuickMovementInitialSpeed register.
    /// </summary>
    /// <seealso cref="Motor2QuickMovementInitialSpeed"/>
    [Description("Filters and selects timestamped messages from the Motor2QuickMovementInitialSpeed register.")]
    public partial class TimestampedMotor2QuickMovementInitialSpeed
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor2QuickMovementInitialSpeed"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor2QuickMovementInitialSpeed.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor2QuickMovementInitialSpeed"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<float> GetPayload(HarpMessage message)
        {
            return Motor2QuickMovementInitialSpeed.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that sets the acceleration for a quick movement, in meters per second^2, for the Motor 1.
    /// </summary>
    [Description("Sets the acceleration for a quick movement, in meters per second^2, for the Motor 1.")]
    public partial class Motor1QuickMovementAcceleration
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor1QuickMovementAcceleration"/> register. This field is constant.
        /// </summary>
        public const int Address = 137;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor1QuickMovementAcceleration"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.Float;

        /// <summary>
        /// Represents the length of the <see cref="Motor1QuickMovementAcceleration"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor1QuickMovementAcceleration"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static float GetPayload(HarpMessage message)
        {
            return message.GetPayloadSingle();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor1QuickMovementAcceleration"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<float> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadSingle();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor1QuickMovementAcceleration"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor1QuickMovementAcceleration"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, float value)
        {
            return HarpMessage.FromSingle(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor1QuickMovementAcceleration"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor1QuickMovementAcceleration"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, float value)
        {
            return HarpMessage.FromSingle(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor1QuickMovementAcceleration register.
    /// </summary>
    /// <seealso cref="Motor1QuickMovementAcceleration"/>
    [Description("Filters and selects timestamped messages from the Motor1QuickMovementAcceleration register.")]
    public partial class TimestampedMotor1QuickMovementAcceleration
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor1QuickMovementAcceleration"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor1QuickMovementAcceleration.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor1QuickMovementAcceleration"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<float> GetPayload(HarpMessage message)
        {
            return Motor1QuickMovementAcceleration.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that sets the acceleration for a quick movement, in meters per second^2, for the Motor 2.
    /// </summary>
    [Description("Sets the acceleration for a quick movement, in meters per second^2, for the Motor 2.")]
    public partial class Motor2QuickMovementAcceleration
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor2QuickMovementAcceleration"/> register. This field is constant.
        /// </summary>
        public const int Address = 138;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor2QuickMovementAcceleration"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.Float;

        /// <summary>
        /// Represents the length of the <see cref="Motor2QuickMovementAcceleration"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor2QuickMovementAcceleration"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static float GetPayload(HarpMessage message)
        {
            return message.GetPayloadSingle();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor2QuickMovementAcceleration"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<float> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadSingle();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor2QuickMovementAcceleration"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor2QuickMovementAcceleration"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, float value)
        {
            return HarpMessage.FromSingle(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor2QuickMovementAcceleration"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor2QuickMovementAcceleration"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, float value)
        {
            return HarpMessage.FromSingle(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor2QuickMovementAcceleration register.
    /// </summary>
    /// <seealso cref="Motor2QuickMovementAcceleration"/>
    [Description("Filters and selects timestamped messages from the Motor2QuickMovementAcceleration register.")]
    public partial class TimestampedMotor2QuickMovementAcceleration
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor2QuickMovementAcceleration"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor2QuickMovementAcceleration.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor2QuickMovementAcceleration"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<float> GetPayload(HarpMessage message)
        {
            return Motor2QuickMovementAcceleration.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that sets the travel distance of a quick movement, in millimeters, for the Motor 1.
    /// </summary>
    [Description("Sets the travel distance of a quick movement, in millimeters, for the Motor 1.")]
    public partial class Motor1QuickMovementDistance
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor1QuickMovementDistance"/> register. This field is constant.
        /// </summary>
        public const int Address = 139;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor1QuickMovementDistance"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.Float;

        /// <summary>
        /// Represents the length of the <see cref="Motor1QuickMovementDistance"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor1QuickMovementDistance"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static float GetPayload(HarpMessage message)
        {
            return message.GetPayloadSingle();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor1QuickMovementDistance"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<float> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadSingle();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor1QuickMovementDistance"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor1QuickMovementDistance"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, float value)
        {
            return HarpMessage.FromSingle(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor1QuickMovementDistance"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor1QuickMovementDistance"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, float value)
        {
            return HarpMessage.FromSingle(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor1QuickMovementDistance register.
    /// </summary>
    /// <seealso cref="Motor1QuickMovementDistance"/>
    [Description("Filters and selects timestamped messages from the Motor1QuickMovementDistance register.")]
    public partial class TimestampedMotor1QuickMovementDistance
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor1QuickMovementDistance"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor1QuickMovementDistance.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor1QuickMovementDistance"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<float> GetPayload(HarpMessage message)
        {
            return Motor1QuickMovementDistance.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that sets the travel distance of a quick movement, in millimeters, for the Motor 2.
    /// </summary>
    [Description("Sets the travel distance of a quick movement, in millimeters, for the Motor 2.")]
    public partial class Motor2QuickMovementDistance
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor2QuickMovementDistance"/> register. This field is constant.
        /// </summary>
        public const int Address = 140;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor2QuickMovementDistance"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.Float;

        /// <summary>
        /// Represents the length of the <see cref="Motor2QuickMovementDistance"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor2QuickMovementDistance"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static float GetPayload(HarpMessage message)
        {
            return message.GetPayloadSingle();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor2QuickMovementDistance"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<float> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadSingle();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor2QuickMovementDistance"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor2QuickMovementDistance"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, float value)
        {
            return HarpMessage.FromSingle(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor2QuickMovementDistance"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor2QuickMovementDistance"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, float value)
        {
            return HarpMessage.FromSingle(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor2QuickMovementDistance register.
    /// </summary>
    /// <seealso cref="Motor2QuickMovementDistance"/>
    [Description("Filters and selects timestamped messages from the Motor2QuickMovementDistance register.")]
    public partial class TimestampedMotor2QuickMovementDistance
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor2QuickMovementDistance"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor2QuickMovementDistance.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor2QuickMovementDistance"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<float> GetPayload(HarpMessage message)
        {
            return Motor2QuickMovementDistance.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that acceleration of motor 0 in steps per second squared, used by every move. The motor accelerates from the speed given by Motor0MaximumStepInterval to the speed given by Motor0StepInterval, cruises, and decelerates symmetrically (trapezoidal profile). Moves are refused when the pulse rates of all moving motors together exceed the device's CPU budget: each motor costs about 2.5 us per pulse and the total must stay below 30% of the CPU (e.g. one motor at 10 us between pulses, or four at 34 us).
    /// </summary>
    [Description("Acceleration of motor 0 in steps per second squared, used by every move. The motor accelerates from the speed given by Motor0MaximumStepInterval to the speed given by Motor0StepInterval, cruises, and decelerates symmetrically (trapezoidal profile). Moves are refused when the pulse rates of all moving motors together exceed the device's CPU budget: each motor costs about 2.5 us per pulse and the total must stay below 30% of the CPU (e.g. one motor at 10 us between pulses, or four at 34 us).")]
    public partial class Motor0Acceleration
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor0Acceleration"/> register. This field is constant.
        /// </summary>
        public const int Address = 141;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor0Acceleration"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U32;

        /// <summary>
        /// Represents the length of the <see cref="Motor0Acceleration"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor0Acceleration"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static uint GetPayload(HarpMessage message)
        {
            return message.GetPayloadUInt32();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor0Acceleration"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<uint> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadUInt32();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor0Acceleration"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor0Acceleration"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, uint value)
        {
            return HarpMessage.FromUInt32(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor0Acceleration"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor0Acceleration"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, uint value)
        {
            return HarpMessage.FromUInt32(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor0Acceleration register.
    /// </summary>
    /// <seealso cref="Motor0Acceleration"/>
    [Description("Filters and selects timestamped messages from the Motor0Acceleration register.")]
    public partial class TimestampedMotor0Acceleration
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor0Acceleration"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor0Acceleration.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor0Acceleration"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<uint> GetPayload(HarpMessage message)
        {
            return Motor0Acceleration.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that acceleration of motor 1 in steps per second squared, used by every move.
    /// </summary>
    [Description("Acceleration of motor 1 in steps per second squared, used by every move.")]
    public partial class Motor1Acceleration
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor1Acceleration"/> register. This field is constant.
        /// </summary>
        public const int Address = 142;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor1Acceleration"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U32;

        /// <summary>
        /// Represents the length of the <see cref="Motor1Acceleration"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor1Acceleration"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static uint GetPayload(HarpMessage message)
        {
            return message.GetPayloadUInt32();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor1Acceleration"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<uint> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadUInt32();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor1Acceleration"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor1Acceleration"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, uint value)
        {
            return HarpMessage.FromUInt32(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor1Acceleration"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor1Acceleration"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, uint value)
        {
            return HarpMessage.FromUInt32(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor1Acceleration register.
    /// </summary>
    /// <seealso cref="Motor1Acceleration"/>
    [Description("Filters and selects timestamped messages from the Motor1Acceleration register.")]
    public partial class TimestampedMotor1Acceleration
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor1Acceleration"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor1Acceleration.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor1Acceleration"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<uint> GetPayload(HarpMessage message)
        {
            return Motor1Acceleration.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that acceleration of motor 2 in steps per second squared, used by every move.
    /// </summary>
    [Description("Acceleration of motor 2 in steps per second squared, used by every move.")]
    public partial class Motor2Acceleration
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor2Acceleration"/> register. This field is constant.
        /// </summary>
        public const int Address = 143;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor2Acceleration"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U32;

        /// <summary>
        /// Represents the length of the <see cref="Motor2Acceleration"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor2Acceleration"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static uint GetPayload(HarpMessage message)
        {
            return message.GetPayloadUInt32();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor2Acceleration"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<uint> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadUInt32();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor2Acceleration"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor2Acceleration"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, uint value)
        {
            return HarpMessage.FromUInt32(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor2Acceleration"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor2Acceleration"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, uint value)
        {
            return HarpMessage.FromUInt32(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor2Acceleration register.
    /// </summary>
    /// <seealso cref="Motor2Acceleration"/>
    [Description("Filters and selects timestamped messages from the Motor2Acceleration register.")]
    public partial class TimestampedMotor2Acceleration
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor2Acceleration"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor2Acceleration.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor2Acceleration"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<uint> GetPayload(HarpMessage message)
        {
            return Motor2Acceleration.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that acceleration of motor 3 in steps per second squared, used by every move.
    /// </summary>
    [Description("Acceleration of motor 3 in steps per second squared, used by every move.")]
    public partial class Motor3Acceleration
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor3Acceleration"/> register. This field is constant.
        /// </summary>
        public const int Address = 144;

        /// <summary>
        /// Represents the payload type of the <see cref="Motor3Acceleration"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U32;

        /// <summary>
        /// Represents the length of the <see cref="Motor3Acceleration"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="Motor3Acceleration"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static uint GetPayload(HarpMessage message)
        {
            return message.GetPayloadUInt32();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="Motor3Acceleration"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<uint> GetTimestampedPayload(HarpMessage message)
        {
            return message.GetTimestampedPayloadUInt32();
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="Motor3Acceleration"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor3Acceleration"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, uint value)
        {
            return HarpMessage.FromUInt32(Address, messageType, value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="Motor3Acceleration"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="Motor3Acceleration"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, uint value)
        {
            return HarpMessage.FromUInt32(Address, timestamp, messageType, value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// Motor3Acceleration register.
    /// </summary>
    /// <seealso cref="Motor3Acceleration"/>
    [Description("Filters and selects timestamped messages from the Motor3Acceleration register.")]
    public partial class TimestampedMotor3Acceleration
    {
        /// <summary>
        /// Represents the address of the <see cref="Motor3Acceleration"/> register. This field is constant.
        /// </summary>
        public const int Address = Motor3Acceleration.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="Motor3Acceleration"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<uint> GetPayload(HarpMessage message)
        {
            return Motor3Acceleration.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that starts homing the motors in the bit mask against the endstop configured in HomingConfig. Each motor runs its own sequence: if the sensor is already triggered it first moves away until it releases (at most 4 x HomingBackoff pulses), then searches toward it at HomingStepInterval (at most HomingSearchDistance pulses), backs off by HomingBackoff pulses, and approaches again at HomingSlowStepInterval (at most 2 x HomingBackoff pulses). The sensor is caught in an interrupt and the motor stops at the next pulse; that point becomes position 0. A motor that is moving is stopped first. Motors already homing are not restarted, so a later write can add motors while others are still homing. The write is refused if a selected driver is disabled, its HomingSearchDistance is 0, or the motors would exceed the CPU budget (see Motor0Acceleration). While homing, the motor's travel limits are ignored (the limit registers are not changed), moves written to it are refused, InputNOpMode stops do not apply to it, and it emits no MotorStopped events; the outcome is reported by HomingState. StopMotors cancels homing, and DisableDigitalInputs is refused for an endstop input in use. Acceleration and start speed come from MotorNAcceleration and MotorNMaximumStepInterval.
    /// </summary>
    [Description("Starts homing the motors in the bit mask against the endstop configured in HomingConfig. Each motor runs its own sequence: if the sensor is already triggered it first moves away until it releases (at most 4 x HomingBackoff pulses), then searches toward it at HomingStepInterval (at most HomingSearchDistance pulses), backs off by HomingBackoff pulses, and approaches again at HomingSlowStepInterval (at most 2 x HomingBackoff pulses). The sensor is caught in an interrupt and the motor stops at the next pulse; that point becomes position 0. A motor that is moving is stopped first. Motors already homing are not restarted, so a later write can add motors while others are still homing. The write is refused if a selected driver is disabled, its HomingSearchDistance is 0, or the motors would exceed the CPU budget (see Motor0Acceleration). While homing, the motor's travel limits are ignored (the limit registers are not changed), moves written to it are refused, InputNOpMode stops do not apply to it, and it emits no MotorStopped events; the outcome is reported by HomingState. StopMotors cancels homing, and DisableDigitalInputs is refused for an endstop input in use. Acceleration and start speed come from MotorNAcceleration and MotorNMaximumStepInterval.")]
    public partial class HomeMotors
    {
        /// <summary>
        /// Represents the address of the <see cref="HomeMotors"/> register. This field is constant.
        /// </summary>
        public const int Address = 145;

        /// <summary>
        /// Represents the payload type of the <see cref="HomeMotors"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="HomeMotors"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        /// <summary>
        /// Returns the payload data for <see cref="HomeMotors"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static StepperMotors GetPayload(HarpMessage message)
        {
            return (StepperMotors)message.GetPayloadByte();
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="HomeMotors"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<StepperMotors> GetTimestampedPayload(HarpMessage message)
        {
            var payload = message.GetTimestampedPayloadByte();
            return Timestamped.Create((StepperMotors)payload.Value, payload.Seconds);
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="HomeMotors"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="HomeMotors"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, StepperMotors value)
        {
            return HarpMessage.FromByte(Address, messageType, (byte)value);
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="HomeMotors"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="HomeMotors"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, StepperMotors value)
        {
            return HarpMessage.FromByte(Address, timestamp, messageType, (byte)value);
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// HomeMotors register.
    /// </summary>
    /// <seealso cref="HomeMotors"/>
    [Description("Filters and selects timestamped messages from the HomeMotors register.")]
    public partial class TimestampedHomeMotors
    {
        /// <summary>
        /// Represents the address of the <see cref="HomeMotors"/> register. This field is constant.
        /// </summary>
        public const int Address = HomeMotors.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="HomeMotors"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<StepperMotors> GetPayload(HarpMessage message)
        {
            return HomeMotors.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that homing state of all motors, emitted whenever it changes. A motor is homed after a successful homing; it is no longer homed when homing starts again, fails or is cancelled, when its driver is disabled, or on a driver error or emergency stop.
    /// </summary>
    [Description("Homing state of all motors, emitted whenever it changes. A motor is homed after a successful homing; it is no longer homed when homing starts again, fails or is cancelled, when its driver is disabled, or on a driver error or emergency stop.")]
    public partial class HomingState
    {
        /// <summary>
        /// Represents the address of the <see cref="HomingState"/> register. This field is constant.
        /// </summary>
        public const int Address = 146;

        /// <summary>
        /// Represents the payload type of the <see cref="HomingState"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="HomingState"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 1;

        static HomingStatePayload ParsePayload(byte payload)
        {
            HomingStatePayload result;
            result.Homed = (StepperMotors)(byte)(payload & 0xF);
            result.Homing = (StepperMotors)(byte)((payload & 0xF0) >> 4);
            return result;
        }

        static byte FormatPayload(HomingStatePayload value)
        {
            byte result;
            result = (byte)((byte)value.Homed & 0xF);
            result |= (byte)(((byte)value.Homing << 4) & 0xF0);
            return result;
        }

        /// <summary>
        /// Returns the payload data for <see cref="HomingState"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static HomingStatePayload GetPayload(HarpMessage message)
        {
            return ParsePayload(message.GetPayloadByte());
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="HomingState"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<HomingStatePayload> GetTimestampedPayload(HarpMessage message)
        {
            var payload = message.GetTimestampedPayloadByte();
            return Timestamped.Create(ParsePayload(payload.Value), payload.Seconds);
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="HomingState"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="HomingState"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, HomingStatePayload value)
        {
            return HarpMessage.FromByte(Address, messageType, FormatPayload(value));
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="HomingState"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="HomingState"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, HomingStatePayload value)
        {
            return HarpMessage.FromByte(Address, timestamp, messageType, FormatPayload(value));
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// HomingState register.
    /// </summary>
    /// <seealso cref="HomingState"/>
    [Description("Filters and selects timestamped messages from the HomingState register.")]
    public partial class TimestampedHomingState
    {
        /// <summary>
        /// Represents the address of the <see cref="HomingState"/> register. This field is constant.
        /// </summary>
        public const int Address = HomingState.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="HomingState"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<HomingStatePayload> GetPayload(HarpMessage message)
        {
            return HomingState.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that endstop configuration of each motor. Bits 0-1 select the digital input (0-3) wired to the endstop; bit 4 (0x10) set means the endstop is at the positive end of travel (default: negative end); bit 5 (0x20) set means the sensor pulls the line low when triggered (default: the line goes high when triggered). Homing enables the input's interrupt, and with it its DigitalInputState events. Default: motor n uses input n, negative end, active high.
    /// </summary>
    [Description("Endstop configuration of each motor. Bits 0-1 select the digital input (0-3) wired to the endstop; bit 4 (0x10) set means the endstop is at the positive end of travel (default: negative end); bit 5 (0x20) set means the sensor pulls the line low when triggered (default: the line goes high when triggered). Homing enables the input's interrupt, and with it its DigitalInputState events. Default: motor n uses input n, negative end, active high.")]
    public partial class HomingConfig
    {
        /// <summary>
        /// Represents the address of the <see cref="HomingConfig"/> register. This field is constant.
        /// </summary>
        public const int Address = 147;

        /// <summary>
        /// Represents the payload type of the <see cref="HomingConfig"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U8;

        /// <summary>
        /// Represents the length of the <see cref="HomingConfig"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 4;

        static HomingConfigPayload ParsePayload(byte[] payload)
        {
            HomingConfigPayload result;
            result.Motor0 = payload[0];
            result.Motor1 = payload[1];
            result.Motor2 = payload[2];
            result.Motor3 = payload[3];
            return result;
        }

        static byte[] FormatPayload(HomingConfigPayload value)
        {
            byte[] result;
            result = new byte[4];
            result[0] = value.Motor0;
            result[1] = value.Motor1;
            result[2] = value.Motor2;
            result[3] = value.Motor3;
            return result;
        }

        /// <summary>
        /// Returns the payload data for <see cref="HomingConfig"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static HomingConfigPayload GetPayload(HarpMessage message)
        {
            return ParsePayload(message.GetPayloadArray<byte>());
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="HomingConfig"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<HomingConfigPayload> GetTimestampedPayload(HarpMessage message)
        {
            var payload = message.GetTimestampedPayloadArray<byte>();
            return Timestamped.Create(ParsePayload(payload.Value), payload.Seconds);
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="HomingConfig"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="HomingConfig"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, HomingConfigPayload value)
        {
            return HarpMessage.FromByte(Address, messageType, FormatPayload(value));
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="HomingConfig"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="HomingConfig"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, HomingConfigPayload value)
        {
            return HarpMessage.FromByte(Address, timestamp, messageType, FormatPayload(value));
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// HomingConfig register.
    /// </summary>
    /// <seealso cref="HomingConfig"/>
    [Description("Filters and selects timestamped messages from the HomingConfig register.")]
    public partial class TimestampedHomingConfig
    {
        /// <summary>
        /// Represents the address of the <see cref="HomingConfig"/> register. This field is constant.
        /// </summary>
        public const int Address = HomingConfig.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="HomingConfig"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<HomingConfigPayload> GetPayload(HarpMessage message)
        {
            return HomingConfig.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that time between pulses, in microseconds, while searching for the endstop and backing off from it (default 100).
    /// </summary>
    [Description("Time between pulses, in microseconds, while searching for the endstop and backing off from it (default 100).")]
    public partial class HomingStepInterval
    {
        /// <summary>
        /// Represents the address of the <see cref="HomingStepInterval"/> register. This field is constant.
        /// </summary>
        public const int Address = 148;

        /// <summary>
        /// Represents the payload type of the <see cref="HomingStepInterval"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U16;

        /// <summary>
        /// Represents the length of the <see cref="HomingStepInterval"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 4;

        static HomingStepIntervalPayload ParsePayload(ushort[] payload)
        {
            HomingStepIntervalPayload result;
            result.Motor0 = payload[0];
            result.Motor1 = payload[1];
            result.Motor2 = payload[2];
            result.Motor3 = payload[3];
            return result;
        }

        static ushort[] FormatPayload(HomingStepIntervalPayload value)
        {
            ushort[] result;
            result = new ushort[4];
            result[0] = value.Motor0;
            result[1] = value.Motor1;
            result[2] = value.Motor2;
            result[3] = value.Motor3;
            return result;
        }

        /// <summary>
        /// Returns the payload data for <see cref="HomingStepInterval"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static HomingStepIntervalPayload GetPayload(HarpMessage message)
        {
            return ParsePayload(message.GetPayloadArray<ushort>());
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="HomingStepInterval"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<HomingStepIntervalPayload> GetTimestampedPayload(HarpMessage message)
        {
            var payload = message.GetTimestampedPayloadArray<ushort>();
            return Timestamped.Create(ParsePayload(payload.Value), payload.Seconds);
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="HomingStepInterval"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="HomingStepInterval"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, HomingStepIntervalPayload value)
        {
            return HarpMessage.FromUInt16(Address, messageType, FormatPayload(value));
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="HomingStepInterval"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="HomingStepInterval"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, HomingStepIntervalPayload value)
        {
            return HarpMessage.FromUInt16(Address, timestamp, messageType, FormatPayload(value));
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// HomingStepInterval register.
    /// </summary>
    /// <seealso cref="HomingStepInterval"/>
    [Description("Filters and selects timestamped messages from the HomingStepInterval register.")]
    public partial class TimestampedHomingStepInterval
    {
        /// <summary>
        /// Represents the address of the <see cref="HomingStepInterval"/> register. This field is constant.
        /// </summary>
        public const int Address = HomingStepInterval.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="HomingStepInterval"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<HomingStepIntervalPayload> GetPayload(HarpMessage message)
        {
            return HomingStepInterval.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that time between pulses, in microseconds, for the final approach to the endstop (default 500). The motor always stops within one pulse of the sensor edge, but at speed the carriage leads the step count by up to tens of pulses, so a slow final approach is what makes position 0 repeatable.
    /// </summary>
    [Description("Time between pulses, in microseconds, for the final approach to the endstop (default 500). The motor always stops within one pulse of the sensor edge, but at speed the carriage leads the step count by up to tens of pulses, so a slow final approach is what makes position 0 repeatable.")]
    public partial class HomingSlowStepInterval
    {
        /// <summary>
        /// Represents the address of the <see cref="HomingSlowStepInterval"/> register. This field is constant.
        /// </summary>
        public const int Address = 149;

        /// <summary>
        /// Represents the payload type of the <see cref="HomingSlowStepInterval"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U16;

        /// <summary>
        /// Represents the length of the <see cref="HomingSlowStepInterval"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 4;

        static HomingSlowStepIntervalPayload ParsePayload(ushort[] payload)
        {
            HomingSlowStepIntervalPayload result;
            result.Motor0 = payload[0];
            result.Motor1 = payload[1];
            result.Motor2 = payload[2];
            result.Motor3 = payload[3];
            return result;
        }

        static ushort[] FormatPayload(HomingSlowStepIntervalPayload value)
        {
            ushort[] result;
            result = new ushort[4];
            result[0] = value.Motor0;
            result[1] = value.Motor1;
            result[2] = value.Motor2;
            result[3] = value.Motor3;
            return result;
        }

        /// <summary>
        /// Returns the payload data for <see cref="HomingSlowStepInterval"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static HomingSlowStepIntervalPayload GetPayload(HarpMessage message)
        {
            return ParsePayload(message.GetPayloadArray<ushort>());
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="HomingSlowStepInterval"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<HomingSlowStepIntervalPayload> GetTimestampedPayload(HarpMessage message)
        {
            var payload = message.GetTimestampedPayloadArray<ushort>();
            return Timestamped.Create(ParsePayload(payload.Value), payload.Seconds);
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="HomingSlowStepInterval"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="HomingSlowStepInterval"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, HomingSlowStepIntervalPayload value)
        {
            return HarpMessage.FromUInt16(Address, messageType, FormatPayload(value));
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="HomingSlowStepInterval"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="HomingSlowStepInterval"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, HomingSlowStepIntervalPayload value)
        {
            return HarpMessage.FromUInt16(Address, timestamp, messageType, FormatPayload(value));
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// HomingSlowStepInterval register.
    /// </summary>
    /// <seealso cref="HomingSlowStepInterval"/>
    [Description("Filters and selects timestamped messages from the HomingSlowStepInterval register.")]
    public partial class TimestampedHomingSlowStepInterval
    {
        /// <summary>
        /// Represents the address of the <see cref="HomingSlowStepInterval"/> register. This field is constant.
        /// </summary>
        public const int Address = HomingSlowStepInterval.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="HomingSlowStepInterval"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<HomingSlowStepIntervalPayload> GetPayload(HarpMessage message)
        {
            return HomingSlowStepInterval.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that maximum number of pulses travelled while searching for the endstop; set it a little above the travel of the stage (e.g. 25600 = 32 mm at 1.25 um for a 30 mm stage). Homing fails if the sensor is not found within it. This is the only protection against a disconnected or dead endstop: an unplugged input reads as 'not triggered' for an active-high sensor, so the motor searches the full distance and pushes against the hard stop for whatever part of it lies beyond the travel. The default 0 refuses HomeMotors for that motor until it is set.
    /// </summary>
    [Description("Maximum number of pulses travelled while searching for the endstop; set it a little above the travel of the stage (e.g. 25600 = 32 mm at 1.25 um for a 30 mm stage). Homing fails if the sensor is not found within it. This is the only protection against a disconnected or dead endstop: an unplugged input reads as 'not triggered' for an active-high sensor, so the motor searches the full distance and pushes against the hard stop for whatever part of it lies beyond the travel. The default 0 refuses HomeMotors for that motor until it is set.")]
    public partial class HomingSearchDistance
    {
        /// <summary>
        /// Represents the address of the <see cref="HomingSearchDistance"/> register. This field is constant.
        /// </summary>
        public const int Address = 150;

        /// <summary>
        /// Represents the payload type of the <see cref="HomingSearchDistance"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U32;

        /// <summary>
        /// Represents the length of the <see cref="HomingSearchDistance"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 4;

        static HomingSearchDistancePayload ParsePayload(uint[] payload)
        {
            HomingSearchDistancePayload result;
            result.Motor0 = payload[0];
            result.Motor1 = payload[1];
            result.Motor2 = payload[2];
            result.Motor3 = payload[3];
            return result;
        }

        static uint[] FormatPayload(HomingSearchDistancePayload value)
        {
            uint[] result;
            result = new uint[4];
            result[0] = value.Motor0;
            result[1] = value.Motor1;
            result[2] = value.Motor2;
            result[3] = value.Motor3;
            return result;
        }

        /// <summary>
        /// Returns the payload data for <see cref="HomingSearchDistance"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static HomingSearchDistancePayload GetPayload(HarpMessage message)
        {
            return ParsePayload(message.GetPayloadArray<uint>());
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="HomingSearchDistance"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<HomingSearchDistancePayload> GetTimestampedPayload(HarpMessage message)
        {
            var payload = message.GetTimestampedPayloadArray<uint>();
            return Timestamped.Create(ParsePayload(payload.Value), payload.Seconds);
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="HomingSearchDistance"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="HomingSearchDistance"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, HomingSearchDistancePayload value)
        {
            return HarpMessage.FromUInt32(Address, messageType, FormatPayload(value));
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="HomingSearchDistance"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="HomingSearchDistance"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, HomingSearchDistancePayload value)
        {
            return HarpMessage.FromUInt32(Address, timestamp, messageType, FormatPayload(value));
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// HomingSearchDistance register.
    /// </summary>
    /// <seealso cref="HomingSearchDistance"/>
    [Description("Filters and selects timestamped messages from the HomingSearchDistance register.")]
    public partial class TimestampedHomingSearchDistance
    {
        /// <summary>
        /// Represents the address of the <see cref="HomingSearchDistance"/> register. This field is constant.
        /// </summary>
        public const int Address = HomingSearchDistance.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="HomingSearchDistance"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<HomingSearchDistancePayload> GetPayload(HarpMessage message)
        {
            return HomingSearchDistance.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents a register that pulses to move away from the endstop between the search and the final approach (default 800). Must be larger than the sensor's hysteresis, or homing fails.
    /// </summary>
    [Description("Pulses to move away from the endstop between the search and the final approach (default 800). Must be larger than the sensor's hysteresis, or homing fails.")]
    public partial class HomingBackoff
    {
        /// <summary>
        /// Represents the address of the <see cref="HomingBackoff"/> register. This field is constant.
        /// </summary>
        public const int Address = 151;

        /// <summary>
        /// Represents the payload type of the <see cref="HomingBackoff"/> register. This field is constant.
        /// </summary>
        public const PayloadType RegisterType = PayloadType.U16;

        /// <summary>
        /// Represents the length of the <see cref="HomingBackoff"/> register. This field is constant.
        /// </summary>
        public const int RegisterLength = 4;

        static HomingBackoffPayload ParsePayload(ushort[] payload)
        {
            HomingBackoffPayload result;
            result.Motor0 = payload[0];
            result.Motor1 = payload[1];
            result.Motor2 = payload[2];
            result.Motor3 = payload[3];
            return result;
        }

        static ushort[] FormatPayload(HomingBackoffPayload value)
        {
            ushort[] result;
            result = new ushort[4];
            result[0] = value.Motor0;
            result[1] = value.Motor1;
            result[2] = value.Motor2;
            result[3] = value.Motor3;
            return result;
        }

        /// <summary>
        /// Returns the payload data for <see cref="HomingBackoff"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the message payload.</returns>
        public static HomingBackoffPayload GetPayload(HarpMessage message)
        {
            return ParsePayload(message.GetPayloadArray<ushort>());
        }

        /// <summary>
        /// Returns the timestamped payload data for <see cref="HomingBackoff"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<HomingBackoffPayload> GetTimestampedPayload(HarpMessage message)
        {
            var payload = message.GetTimestampedPayloadArray<ushort>();
            return Timestamped.Create(ParsePayload(payload.Value), payload.Seconds);
        }

        /// <summary>
        /// Returns a Harp message for the <see cref="HomingBackoff"/> register.
        /// </summary>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="HomingBackoff"/> register
        /// with the specified message type and payload.
        /// </returns>
        public static HarpMessage FromPayload(MessageType messageType, HomingBackoffPayload value)
        {
            return HarpMessage.FromUInt16(Address, messageType, FormatPayload(value));
        }

        /// <summary>
        /// Returns a timestamped Harp message for the <see cref="HomingBackoff"/>
        /// register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">The type of the Harp message.</param>
        /// <param name="value">The value to be stored in the message payload.</param>
        /// <returns>
        /// A <see cref="HarpMessage"/> object for the <see cref="HomingBackoff"/> register
        /// with the specified message type, timestamp, and payload.
        /// </returns>
        public static HarpMessage FromPayload(double timestamp, MessageType messageType, HomingBackoffPayload value)
        {
            return HarpMessage.FromUInt16(Address, timestamp, messageType, FormatPayload(value));
        }
    }

    /// <summary>
    /// Provides methods for manipulating timestamped messages from the
    /// HomingBackoff register.
    /// </summary>
    /// <seealso cref="HomingBackoff"/>
    [Description("Filters and selects timestamped messages from the HomingBackoff register.")]
    public partial class TimestampedHomingBackoff
    {
        /// <summary>
        /// Represents the address of the <see cref="HomingBackoff"/> register. This field is constant.
        /// </summary>
        public const int Address = HomingBackoff.Address;

        /// <summary>
        /// Returns timestamped payload data for <see cref="HomingBackoff"/> register messages.
        /// </summary>
        /// <param name="message">A <see cref="HarpMessage"/> object representing the register message.</param>
        /// <returns>A value representing the timestamped message payload.</returns>
        public static Timestamped<HomingBackoffPayload> GetPayload(HarpMessage message)
        {
            return HomingBackoff.GetTimestampedPayload(message);
        }
    }

    /// <summary>
    /// Represents an operator which creates standard message payloads for the
    /// StepperDriver device.
    /// </summary>
    /// <seealso cref="CreateEnableDriverPayload"/>
    /// <seealso cref="CreateDisableDriverPayload"/>
    /// <seealso cref="CreateEnableEncodersPayload"/>
    /// <seealso cref="CreateDisableEncodersPayload"/>
    /// <seealso cref="CreateEnableDigitalInputsPayload"/>
    /// <seealso cref="CreateDisableDigitalInputsPayload"/>
    /// <seealso cref="CreateMotor0OperationModePayload"/>
    /// <seealso cref="CreateMotor1OperationModePayload"/>
    /// <seealso cref="CreateMotor2OperationModePayload"/>
    /// <seealso cref="CreateMotor3OperationModePayload"/>
    /// <seealso cref="CreateMotor0MicrostepResolutionPayload"/>
    /// <seealso cref="CreateMotor1MicrostepResolutionPayload"/>
    /// <seealso cref="CreateMotor2MicrostepResolutionPayload"/>
    /// <seealso cref="CreateMotor3MicrostepResolutionPayload"/>
    /// <seealso cref="CreateMotor0MaximumRunCurrentPayload"/>
    /// <seealso cref="CreateMotor1MaximumRunCurrentPayload"/>
    /// <seealso cref="CreateMotor2MaximumRunCurrentPayload"/>
    /// <seealso cref="CreateMotor3MaximumRunCurrentPayload"/>
    /// <seealso cref="CreateMotor0HoldCurrentReductionPayload"/>
    /// <seealso cref="CreateMotor1HoldCurrentReductionPayload"/>
    /// <seealso cref="CreateMotor2HoldCurrentReductionPayload"/>
    /// <seealso cref="CreateMotor3HoldCurrentReductionPayload"/>
    /// <seealso cref="CreateMotor0StepIntervalPayload"/>
    /// <seealso cref="CreateMotor1StepIntervalPayload"/>
    /// <seealso cref="CreateMotor2StepIntervalPayload"/>
    /// <seealso cref="CreateMotor3StepIntervalPayload"/>
    /// <seealso cref="CreateMotor0MaximumStepIntervalPayload"/>
    /// <seealso cref="CreateMotor1MaximumStepIntervalPayload"/>
    /// <seealso cref="CreateMotor2MaximumStepIntervalPayload"/>
    /// <seealso cref="CreateMotor3MaximumStepIntervalPayload"/>
    /// <seealso cref="CreateMotor0StepAccelerationIntervalPayload"/>
    /// <seealso cref="CreateMotor1StepAccelerationIntervalPayload"/>
    /// <seealso cref="CreateMotor2StepAccelerationIntervalPayload"/>
    /// <seealso cref="CreateMotor3StepAccelerationIntervalPayload"/>
    /// <seealso cref="CreateEncoderModePayload"/>
    /// <seealso cref="CreateEncoderSamplingRatePayload"/>
    /// <seealso cref="CreateInput0OpModePayload"/>
    /// <seealso cref="CreateInput1OpModePayload"/>
    /// <seealso cref="CreateInput2OpModePayload"/>
    /// <seealso cref="CreateInput3OpModePayload"/>
    /// <seealso cref="CreateInterlockEnabledPayload"/>
    /// <seealso cref="CreateAccumulatedStepsSamplingRatePayload"/>
    /// <seealso cref="CreateMotorStoppedPayload"/>
    /// <seealso cref="CreateMotorOverVoltageDetectionPayload"/>
    /// <seealso cref="CreateMotorRaisedErrorPayload"/>
    /// <seealso cref="CreateEncodersPayload"/>
    /// <seealso cref="CreateDigitalInputStatePayload"/>
    /// <seealso cref="CreateDeviceStatePayload"/>
    /// <seealso cref="CreateMoveRelativePayload"/>
    /// <seealso cref="CreateMotor0MoveRelativePayload"/>
    /// <seealso cref="CreateMotor1MoveRelativePayload"/>
    /// <seealso cref="CreateMotor2MoveRelativePayload"/>
    /// <seealso cref="CreateMotor3MoveRelativePayload"/>
    /// <seealso cref="CreateMoveAbsolutePayload"/>
    /// <seealso cref="CreateMotor0MoveAbsolutePayload"/>
    /// <seealso cref="CreateMotor1MoveAbsolutePayload"/>
    /// <seealso cref="CreateMotor2MoveAbsolutePayload"/>
    /// <seealso cref="CreateMotor3MoveAbsolutePayload"/>
    /// <seealso cref="CreateAccumulatedStepsPayload"/>
    /// <seealso cref="CreateMotor0AccumulatedStepsPayload"/>
    /// <seealso cref="CreateMotor1AccumulatedStepsPayload"/>
    /// <seealso cref="CreateMotor2AccumulatedStepsPayload"/>
    /// <seealso cref="CreateMotor3AccumulatedStepsPayload"/>
    /// <seealso cref="CreateMaxPositionPayload"/>
    /// <seealso cref="CreateMotor0MaxPositionPayload"/>
    /// <seealso cref="CreateMotor1MaxPositionPayload"/>
    /// <seealso cref="CreateMotor2MaxPositionPayload"/>
    /// <seealso cref="CreateMotor3MaxPositionPayload"/>
    /// <seealso cref="CreateMinPositionPayload"/>
    /// <seealso cref="CreateMotor0MinPositionPayload"/>
    /// <seealso cref="CreateMotor1MinPositionPayload"/>
    /// <seealso cref="CreateMotor2MinPositionPayload"/>
    /// <seealso cref="CreateMotor3MinPositionPayload"/>
    /// <seealso cref="CreateStepRelativePayload"/>
    /// <seealso cref="CreateMotor0StepRelativePayload"/>
    /// <seealso cref="CreateMotor1StepRelativePayload"/>
    /// <seealso cref="CreateMotor2StepRelativePayload"/>
    /// <seealso cref="CreateMotor3StepRelativePayload"/>
    /// <seealso cref="CreateStopMotorsPayload"/>
    /// <seealso cref="CreateResetEncodersPayload"/>
    /// <seealso cref="CreateTriggerQuickMovementPayload"/>
    /// <seealso cref="CreateMotor1QuickMovementPulseDistancePayload"/>
    /// <seealso cref="CreateMotor2QuickMovementPulseDistancePayload"/>
    /// <seealso cref="CreateMotor1QuickMovementNominalSpeedPayload"/>
    /// <seealso cref="CreateMotor2QuickMovementNominalSpeedPayload"/>
    /// <seealso cref="CreateMotor1QuickMovementInitialSpeedPayload"/>
    /// <seealso cref="CreateMotor2QuickMovementInitialSpeedPayload"/>
    /// <seealso cref="CreateMotor1QuickMovementAccelerationPayload"/>
    /// <seealso cref="CreateMotor2QuickMovementAccelerationPayload"/>
    /// <seealso cref="CreateMotor1QuickMovementDistancePayload"/>
    /// <seealso cref="CreateMotor2QuickMovementDistancePayload"/>
    /// <seealso cref="CreateMotor0AccelerationPayload"/>
    /// <seealso cref="CreateMotor1AccelerationPayload"/>
    /// <seealso cref="CreateMotor2AccelerationPayload"/>
    /// <seealso cref="CreateMotor3AccelerationPayload"/>
    /// <seealso cref="CreateHomeMotorsPayload"/>
    /// <seealso cref="CreateHomingStatePayload"/>
    /// <seealso cref="CreateHomingConfigPayload"/>
    /// <seealso cref="CreateHomingStepIntervalPayload"/>
    /// <seealso cref="CreateHomingSlowStepIntervalPayload"/>
    /// <seealso cref="CreateHomingSearchDistancePayload"/>
    /// <seealso cref="CreateHomingBackoffPayload"/>
    [XmlInclude(typeof(CreateEnableDriverPayload))]
    [XmlInclude(typeof(CreateDisableDriverPayload))]
    [XmlInclude(typeof(CreateEnableEncodersPayload))]
    [XmlInclude(typeof(CreateDisableEncodersPayload))]
    [XmlInclude(typeof(CreateEnableDigitalInputsPayload))]
    [XmlInclude(typeof(CreateDisableDigitalInputsPayload))]
    [XmlInclude(typeof(CreateMotor0OperationModePayload))]
    [XmlInclude(typeof(CreateMotor1OperationModePayload))]
    [XmlInclude(typeof(CreateMotor2OperationModePayload))]
    [XmlInclude(typeof(CreateMotor3OperationModePayload))]
    [XmlInclude(typeof(CreateMotor0MicrostepResolutionPayload))]
    [XmlInclude(typeof(CreateMotor1MicrostepResolutionPayload))]
    [XmlInclude(typeof(CreateMotor2MicrostepResolutionPayload))]
    [XmlInclude(typeof(CreateMotor3MicrostepResolutionPayload))]
    [XmlInclude(typeof(CreateMotor0MaximumRunCurrentPayload))]
    [XmlInclude(typeof(CreateMotor1MaximumRunCurrentPayload))]
    [XmlInclude(typeof(CreateMotor2MaximumRunCurrentPayload))]
    [XmlInclude(typeof(CreateMotor3MaximumRunCurrentPayload))]
    [XmlInclude(typeof(CreateMotor0HoldCurrentReductionPayload))]
    [XmlInclude(typeof(CreateMotor1HoldCurrentReductionPayload))]
    [XmlInclude(typeof(CreateMotor2HoldCurrentReductionPayload))]
    [XmlInclude(typeof(CreateMotor3HoldCurrentReductionPayload))]
    [XmlInclude(typeof(CreateMotor0StepIntervalPayload))]
    [XmlInclude(typeof(CreateMotor1StepIntervalPayload))]
    [XmlInclude(typeof(CreateMotor2StepIntervalPayload))]
    [XmlInclude(typeof(CreateMotor3StepIntervalPayload))]
    [XmlInclude(typeof(CreateMotor0MaximumStepIntervalPayload))]
    [XmlInclude(typeof(CreateMotor1MaximumStepIntervalPayload))]
    [XmlInclude(typeof(CreateMotor2MaximumStepIntervalPayload))]
    [XmlInclude(typeof(CreateMotor3MaximumStepIntervalPayload))]
    [XmlInclude(typeof(CreateMotor0StepAccelerationIntervalPayload))]
    [XmlInclude(typeof(CreateMotor1StepAccelerationIntervalPayload))]
    [XmlInclude(typeof(CreateMotor2StepAccelerationIntervalPayload))]
    [XmlInclude(typeof(CreateMotor3StepAccelerationIntervalPayload))]
    [XmlInclude(typeof(CreateEncoderModePayload))]
    [XmlInclude(typeof(CreateEncoderSamplingRatePayload))]
    [XmlInclude(typeof(CreateInput0OpModePayload))]
    [XmlInclude(typeof(CreateInput1OpModePayload))]
    [XmlInclude(typeof(CreateInput2OpModePayload))]
    [XmlInclude(typeof(CreateInput3OpModePayload))]
    [XmlInclude(typeof(CreateInterlockEnabledPayload))]
    [XmlInclude(typeof(CreateAccumulatedStepsSamplingRatePayload))]
    [XmlInclude(typeof(CreateMotorStoppedPayload))]
    [XmlInclude(typeof(CreateMotorOverVoltageDetectionPayload))]
    [XmlInclude(typeof(CreateMotorRaisedErrorPayload))]
    [XmlInclude(typeof(CreateEncodersPayload))]
    [XmlInclude(typeof(CreateDigitalInputStatePayload))]
    [XmlInclude(typeof(CreateDeviceStatePayload))]
    [XmlInclude(typeof(CreateMoveRelativePayload))]
    [XmlInclude(typeof(CreateMotor0MoveRelativePayload))]
    [XmlInclude(typeof(CreateMotor1MoveRelativePayload))]
    [XmlInclude(typeof(CreateMotor2MoveRelativePayload))]
    [XmlInclude(typeof(CreateMotor3MoveRelativePayload))]
    [XmlInclude(typeof(CreateMoveAbsolutePayload))]
    [XmlInclude(typeof(CreateMotor0MoveAbsolutePayload))]
    [XmlInclude(typeof(CreateMotor1MoveAbsolutePayload))]
    [XmlInclude(typeof(CreateMotor2MoveAbsolutePayload))]
    [XmlInclude(typeof(CreateMotor3MoveAbsolutePayload))]
    [XmlInclude(typeof(CreateAccumulatedStepsPayload))]
    [XmlInclude(typeof(CreateMotor0AccumulatedStepsPayload))]
    [XmlInclude(typeof(CreateMotor1AccumulatedStepsPayload))]
    [XmlInclude(typeof(CreateMotor2AccumulatedStepsPayload))]
    [XmlInclude(typeof(CreateMotor3AccumulatedStepsPayload))]
    [XmlInclude(typeof(CreateMaxPositionPayload))]
    [XmlInclude(typeof(CreateMotor0MaxPositionPayload))]
    [XmlInclude(typeof(CreateMotor1MaxPositionPayload))]
    [XmlInclude(typeof(CreateMotor2MaxPositionPayload))]
    [XmlInclude(typeof(CreateMotor3MaxPositionPayload))]
    [XmlInclude(typeof(CreateMinPositionPayload))]
    [XmlInclude(typeof(CreateMotor0MinPositionPayload))]
    [XmlInclude(typeof(CreateMotor1MinPositionPayload))]
    [XmlInclude(typeof(CreateMotor2MinPositionPayload))]
    [XmlInclude(typeof(CreateMotor3MinPositionPayload))]
    [XmlInclude(typeof(CreateStepRelativePayload))]
    [XmlInclude(typeof(CreateMotor0StepRelativePayload))]
    [XmlInclude(typeof(CreateMotor1StepRelativePayload))]
    [XmlInclude(typeof(CreateMotor2StepRelativePayload))]
    [XmlInclude(typeof(CreateMotor3StepRelativePayload))]
    [XmlInclude(typeof(CreateStopMotorsPayload))]
    [XmlInclude(typeof(CreateResetEncodersPayload))]
    [XmlInclude(typeof(CreateTriggerQuickMovementPayload))]
    [XmlInclude(typeof(CreateMotor1QuickMovementPulseDistancePayload))]
    [XmlInclude(typeof(CreateMotor2QuickMovementPulseDistancePayload))]
    [XmlInclude(typeof(CreateMotor1QuickMovementNominalSpeedPayload))]
    [XmlInclude(typeof(CreateMotor2QuickMovementNominalSpeedPayload))]
    [XmlInclude(typeof(CreateMotor1QuickMovementInitialSpeedPayload))]
    [XmlInclude(typeof(CreateMotor2QuickMovementInitialSpeedPayload))]
    [XmlInclude(typeof(CreateMotor1QuickMovementAccelerationPayload))]
    [XmlInclude(typeof(CreateMotor2QuickMovementAccelerationPayload))]
    [XmlInclude(typeof(CreateMotor1QuickMovementDistancePayload))]
    [XmlInclude(typeof(CreateMotor2QuickMovementDistancePayload))]
    [XmlInclude(typeof(CreateMotor0AccelerationPayload))]
    [XmlInclude(typeof(CreateMotor1AccelerationPayload))]
    [XmlInclude(typeof(CreateMotor2AccelerationPayload))]
    [XmlInclude(typeof(CreateMotor3AccelerationPayload))]
    [XmlInclude(typeof(CreateHomeMotorsPayload))]
    [XmlInclude(typeof(CreateHomingStatePayload))]
    [XmlInclude(typeof(CreateHomingConfigPayload))]
    [XmlInclude(typeof(CreateHomingStepIntervalPayload))]
    [XmlInclude(typeof(CreateHomingSlowStepIntervalPayload))]
    [XmlInclude(typeof(CreateHomingSearchDistancePayload))]
    [XmlInclude(typeof(CreateHomingBackoffPayload))]
    [XmlInclude(typeof(CreateTimestampedEnableDriverPayload))]
    [XmlInclude(typeof(CreateTimestampedDisableDriverPayload))]
    [XmlInclude(typeof(CreateTimestampedEnableEncodersPayload))]
    [XmlInclude(typeof(CreateTimestampedDisableEncodersPayload))]
    [XmlInclude(typeof(CreateTimestampedEnableDigitalInputsPayload))]
    [XmlInclude(typeof(CreateTimestampedDisableDigitalInputsPayload))]
    [XmlInclude(typeof(CreateTimestampedMotor0OperationModePayload))]
    [XmlInclude(typeof(CreateTimestampedMotor1OperationModePayload))]
    [XmlInclude(typeof(CreateTimestampedMotor2OperationModePayload))]
    [XmlInclude(typeof(CreateTimestampedMotor3OperationModePayload))]
    [XmlInclude(typeof(CreateTimestampedMotor0MicrostepResolutionPayload))]
    [XmlInclude(typeof(CreateTimestampedMotor1MicrostepResolutionPayload))]
    [XmlInclude(typeof(CreateTimestampedMotor2MicrostepResolutionPayload))]
    [XmlInclude(typeof(CreateTimestampedMotor3MicrostepResolutionPayload))]
    [XmlInclude(typeof(CreateTimestampedMotor0MaximumRunCurrentPayload))]
    [XmlInclude(typeof(CreateTimestampedMotor1MaximumRunCurrentPayload))]
    [XmlInclude(typeof(CreateTimestampedMotor2MaximumRunCurrentPayload))]
    [XmlInclude(typeof(CreateTimestampedMotor3MaximumRunCurrentPayload))]
    [XmlInclude(typeof(CreateTimestampedMotor0HoldCurrentReductionPayload))]
    [XmlInclude(typeof(CreateTimestampedMotor1HoldCurrentReductionPayload))]
    [XmlInclude(typeof(CreateTimestampedMotor2HoldCurrentReductionPayload))]
    [XmlInclude(typeof(CreateTimestampedMotor3HoldCurrentReductionPayload))]
    [XmlInclude(typeof(CreateTimestampedMotor0StepIntervalPayload))]
    [XmlInclude(typeof(CreateTimestampedMotor1StepIntervalPayload))]
    [XmlInclude(typeof(CreateTimestampedMotor2StepIntervalPayload))]
    [XmlInclude(typeof(CreateTimestampedMotor3StepIntervalPayload))]
    [XmlInclude(typeof(CreateTimestampedMotor0MaximumStepIntervalPayload))]
    [XmlInclude(typeof(CreateTimestampedMotor1MaximumStepIntervalPayload))]
    [XmlInclude(typeof(CreateTimestampedMotor2MaximumStepIntervalPayload))]
    [XmlInclude(typeof(CreateTimestampedMotor3MaximumStepIntervalPayload))]
    [XmlInclude(typeof(CreateTimestampedMotor0StepAccelerationIntervalPayload))]
    [XmlInclude(typeof(CreateTimestampedMotor1StepAccelerationIntervalPayload))]
    [XmlInclude(typeof(CreateTimestampedMotor2StepAccelerationIntervalPayload))]
    [XmlInclude(typeof(CreateTimestampedMotor3StepAccelerationIntervalPayload))]
    [XmlInclude(typeof(CreateTimestampedEncoderModePayload))]
    [XmlInclude(typeof(CreateTimestampedEncoderSamplingRatePayload))]
    [XmlInclude(typeof(CreateTimestampedInput0OpModePayload))]
    [XmlInclude(typeof(CreateTimestampedInput1OpModePayload))]
    [XmlInclude(typeof(CreateTimestampedInput2OpModePayload))]
    [XmlInclude(typeof(CreateTimestampedInput3OpModePayload))]
    [XmlInclude(typeof(CreateTimestampedInterlockEnabledPayload))]
    [XmlInclude(typeof(CreateTimestampedAccumulatedStepsSamplingRatePayload))]
    [XmlInclude(typeof(CreateTimestampedMotorStoppedPayload))]
    [XmlInclude(typeof(CreateTimestampedMotorOverVoltageDetectionPayload))]
    [XmlInclude(typeof(CreateTimestampedMotorRaisedErrorPayload))]
    [XmlInclude(typeof(CreateTimestampedEncodersPayload))]
    [XmlInclude(typeof(CreateTimestampedDigitalInputStatePayload))]
    [XmlInclude(typeof(CreateTimestampedDeviceStatePayload))]
    [XmlInclude(typeof(CreateTimestampedMoveRelativePayload))]
    [XmlInclude(typeof(CreateTimestampedMotor0MoveRelativePayload))]
    [XmlInclude(typeof(CreateTimestampedMotor1MoveRelativePayload))]
    [XmlInclude(typeof(CreateTimestampedMotor2MoveRelativePayload))]
    [XmlInclude(typeof(CreateTimestampedMotor3MoveRelativePayload))]
    [XmlInclude(typeof(CreateTimestampedMoveAbsolutePayload))]
    [XmlInclude(typeof(CreateTimestampedMotor0MoveAbsolutePayload))]
    [XmlInclude(typeof(CreateTimestampedMotor1MoveAbsolutePayload))]
    [XmlInclude(typeof(CreateTimestampedMotor2MoveAbsolutePayload))]
    [XmlInclude(typeof(CreateTimestampedMotor3MoveAbsolutePayload))]
    [XmlInclude(typeof(CreateTimestampedAccumulatedStepsPayload))]
    [XmlInclude(typeof(CreateTimestampedMotor0AccumulatedStepsPayload))]
    [XmlInclude(typeof(CreateTimestampedMotor1AccumulatedStepsPayload))]
    [XmlInclude(typeof(CreateTimestampedMotor2AccumulatedStepsPayload))]
    [XmlInclude(typeof(CreateTimestampedMotor3AccumulatedStepsPayload))]
    [XmlInclude(typeof(CreateTimestampedMaxPositionPayload))]
    [XmlInclude(typeof(CreateTimestampedMotor0MaxPositionPayload))]
    [XmlInclude(typeof(CreateTimestampedMotor1MaxPositionPayload))]
    [XmlInclude(typeof(CreateTimestampedMotor2MaxPositionPayload))]
    [XmlInclude(typeof(CreateTimestampedMotor3MaxPositionPayload))]
    [XmlInclude(typeof(CreateTimestampedMinPositionPayload))]
    [XmlInclude(typeof(CreateTimestampedMotor0MinPositionPayload))]
    [XmlInclude(typeof(CreateTimestampedMotor1MinPositionPayload))]
    [XmlInclude(typeof(CreateTimestampedMotor2MinPositionPayload))]
    [XmlInclude(typeof(CreateTimestampedMotor3MinPositionPayload))]
    [XmlInclude(typeof(CreateTimestampedStepRelativePayload))]
    [XmlInclude(typeof(CreateTimestampedMotor0StepRelativePayload))]
    [XmlInclude(typeof(CreateTimestampedMotor1StepRelativePayload))]
    [XmlInclude(typeof(CreateTimestampedMotor2StepRelativePayload))]
    [XmlInclude(typeof(CreateTimestampedMotor3StepRelativePayload))]
    [XmlInclude(typeof(CreateTimestampedStopMotorsPayload))]
    [XmlInclude(typeof(CreateTimestampedResetEncodersPayload))]
    [XmlInclude(typeof(CreateTimestampedTriggerQuickMovementPayload))]
    [XmlInclude(typeof(CreateTimestampedMotor1QuickMovementPulseDistancePayload))]
    [XmlInclude(typeof(CreateTimestampedMotor2QuickMovementPulseDistancePayload))]
    [XmlInclude(typeof(CreateTimestampedMotor1QuickMovementNominalSpeedPayload))]
    [XmlInclude(typeof(CreateTimestampedMotor2QuickMovementNominalSpeedPayload))]
    [XmlInclude(typeof(CreateTimestampedMotor1QuickMovementInitialSpeedPayload))]
    [XmlInclude(typeof(CreateTimestampedMotor2QuickMovementInitialSpeedPayload))]
    [XmlInclude(typeof(CreateTimestampedMotor1QuickMovementAccelerationPayload))]
    [XmlInclude(typeof(CreateTimestampedMotor2QuickMovementAccelerationPayload))]
    [XmlInclude(typeof(CreateTimestampedMotor1QuickMovementDistancePayload))]
    [XmlInclude(typeof(CreateTimestampedMotor2QuickMovementDistancePayload))]
    [XmlInclude(typeof(CreateTimestampedMotor0AccelerationPayload))]
    [XmlInclude(typeof(CreateTimestampedMotor1AccelerationPayload))]
    [XmlInclude(typeof(CreateTimestampedMotor2AccelerationPayload))]
    [XmlInclude(typeof(CreateTimestampedMotor3AccelerationPayload))]
    [XmlInclude(typeof(CreateTimestampedHomeMotorsPayload))]
    [XmlInclude(typeof(CreateTimestampedHomingStatePayload))]
    [XmlInclude(typeof(CreateTimestampedHomingConfigPayload))]
    [XmlInclude(typeof(CreateTimestampedHomingStepIntervalPayload))]
    [XmlInclude(typeof(CreateTimestampedHomingSlowStepIntervalPayload))]
    [XmlInclude(typeof(CreateTimestampedHomingSearchDistancePayload))]
    [XmlInclude(typeof(CreateTimestampedHomingBackoffPayload))]
    [Description("Creates standard message payloads for the StepperDriver device.")]
    public partial class CreateMessage : CreateMessageBuilder, INamedElement
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CreateMessage"/> class.
        /// </summary>
        public CreateMessage()
        {
            Payload = new CreateEnableDriverPayload();
        }

        string INamedElement.Name => $"{nameof(StepperDriver)}.{GetElementDisplayName(Payload)}";
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that enables the driver for a specific motor. If the driver is already enabled, the driver remains enabled.
    /// </summary>
    [DisplayName("EnableDriverPayload")]
    [Description("Creates a message payload that enables the driver for a specific motor. If the driver is already enabled, the driver remains enabled.")]
    public partial class CreateEnableDriverPayload
    {
        /// <summary>
        /// Gets or sets the value that enables the driver for a specific motor. If the driver is already enabled, the driver remains enabled.
        /// </summary>
        [Description("The value that enables the driver for a specific motor. If the driver is already enabled, the driver remains enabled.")]
        public StepperMotors EnableDriver { get; set; }

        /// <summary>
        /// Creates a message payload for the EnableDriver register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public StepperMotors GetPayload()
        {
            return EnableDriver;
        }

        /// <summary>
        /// Creates a message that enables the driver for a specific motor. If the driver is already enabled, the driver remains enabled.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the EnableDriver register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.EnableDriver.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that enables the driver for a specific motor. If the driver is already enabled, the driver remains enabled.
    /// </summary>
    [DisplayName("TimestampedEnableDriverPayload")]
    [Description("Creates a timestamped message payload that enables the driver for a specific motor. If the driver is already enabled, the driver remains enabled.")]
    public partial class CreateTimestampedEnableDriverPayload : CreateEnableDriverPayload
    {
        /// <summary>
        /// Creates a timestamped message that enables the driver for a specific motor. If the driver is already enabled, the driver remains enabled.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the EnableDriver register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.EnableDriver.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that disables the driver for a specific stepper motor, which prevents current from being sent to the motor or load. If the driver is already disabled, the driver remains disabled.
    /// </summary>
    [DisplayName("DisableDriverPayload")]
    [Description("Creates a message payload that disables the driver for a specific stepper motor, which prevents current from being sent to the motor or load. If the driver is already disabled, the driver remains disabled.")]
    public partial class CreateDisableDriverPayload
    {
        /// <summary>
        /// Gets or sets the value that disables the driver for a specific stepper motor, which prevents current from being sent to the motor or load. If the driver is already disabled, the driver remains disabled.
        /// </summary>
        [Description("The value that disables the driver for a specific stepper motor, which prevents current from being sent to the motor or load. If the driver is already disabled, the driver remains disabled.")]
        public StepperMotors DisableDriver { get; set; }

        /// <summary>
        /// Creates a message payload for the DisableDriver register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public StepperMotors GetPayload()
        {
            return DisableDriver;
        }

        /// <summary>
        /// Creates a message that disables the driver for a specific stepper motor, which prevents current from being sent to the motor or load. If the driver is already disabled, the driver remains disabled.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the DisableDriver register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.DisableDriver.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that disables the driver for a specific stepper motor, which prevents current from being sent to the motor or load. If the driver is already disabled, the driver remains disabled.
    /// </summary>
    [DisplayName("TimestampedDisableDriverPayload")]
    [Description("Creates a timestamped message payload that disables the driver for a specific stepper motor, which prevents current from being sent to the motor or load. If the driver is already disabled, the driver remains disabled.")]
    public partial class CreateTimestampedDisableDriverPayload : CreateDisableDriverPayload
    {
        /// <summary>
        /// Creates a timestamped message that disables the driver for a specific stepper motor, which prevents current from being sent to the motor or load. If the driver is already disabled, the driver remains disabled.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the DisableDriver register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.DisableDriver.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that specifies a set of port quadrature counters to enable in the device.
    /// </summary>
    [DisplayName("EnableEncodersPayload")]
    [Description("Creates a message payload that specifies a set of port quadrature counters to enable in the device.")]
    public partial class CreateEnableEncodersPayload
    {
        /// <summary>
        /// Gets or sets the value that specifies a set of port quadrature counters to enable in the device.
        /// </summary>
        [Description("The value that specifies a set of port quadrature counters to enable in the device.")]
        public QuadratureEncoders EnableEncoders { get; set; }

        /// <summary>
        /// Creates a message payload for the EnableEncoders register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public QuadratureEncoders GetPayload()
        {
            return EnableEncoders;
        }

        /// <summary>
        /// Creates a message that specifies a set of port quadrature counters to enable in the device.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the EnableEncoders register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.EnableEncoders.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that specifies a set of port quadrature counters to enable in the device.
    /// </summary>
    [DisplayName("TimestampedEnableEncodersPayload")]
    [Description("Creates a timestamped message payload that specifies a set of port quadrature counters to enable in the device.")]
    public partial class CreateTimestampedEnableEncodersPayload : CreateEnableEncodersPayload
    {
        /// <summary>
        /// Creates a timestamped message that specifies a set of port quadrature counters to enable in the device.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the EnableEncoders register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.EnableEncoders.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that specifies a set of port quadrature counters to disable in the device.
    /// </summary>
    [DisplayName("DisableEncodersPayload")]
    [Description("Creates a message payload that specifies a set of port quadrature counters to disable in the device.")]
    public partial class CreateDisableEncodersPayload
    {
        /// <summary>
        /// Gets or sets the value that specifies a set of port quadrature counters to disable in the device.
        /// </summary>
        [Description("The value that specifies a set of port quadrature counters to disable in the device.")]
        public QuadratureEncoders DisableEncoders { get; set; }

        /// <summary>
        /// Creates a message payload for the DisableEncoders register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public QuadratureEncoders GetPayload()
        {
            return DisableEncoders;
        }

        /// <summary>
        /// Creates a message that specifies a set of port quadrature counters to disable in the device.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the DisableEncoders register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.DisableEncoders.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that specifies a set of port quadrature counters to disable in the device.
    /// </summary>
    [DisplayName("TimestampedDisableEncodersPayload")]
    [Description("Creates a timestamped message payload that specifies a set of port quadrature counters to disable in the device.")]
    public partial class CreateTimestampedDisableEncodersPayload : CreateDisableEncodersPayload
    {
        /// <summary>
        /// Creates a timestamped message that specifies a set of port quadrature counters to disable in the device.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the DisableEncoders register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.DisableEncoders.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that specifies a set of digital inputs to enable in the device.
    /// </summary>
    [DisplayName("EnableDigitalInputsPayload")]
    [Description("Creates a message payload that specifies a set of digital inputs to enable in the device.")]
    public partial class CreateEnableDigitalInputsPayload
    {
        /// <summary>
        /// Gets or sets the value that specifies a set of digital inputs to enable in the device.
        /// </summary>
        [Description("The value that specifies a set of digital inputs to enable in the device.")]
        public DigitalInputs EnableDigitalInputs { get; set; }

        /// <summary>
        /// Creates a message payload for the EnableDigitalInputs register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public DigitalInputs GetPayload()
        {
            return EnableDigitalInputs;
        }

        /// <summary>
        /// Creates a message that specifies a set of digital inputs to enable in the device.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the EnableDigitalInputs register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.EnableDigitalInputs.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that specifies a set of digital inputs to enable in the device.
    /// </summary>
    [DisplayName("TimestampedEnableDigitalInputsPayload")]
    [Description("Creates a timestamped message payload that specifies a set of digital inputs to enable in the device.")]
    public partial class CreateTimestampedEnableDigitalInputsPayload : CreateEnableDigitalInputsPayload
    {
        /// <summary>
        /// Creates a timestamped message that specifies a set of digital inputs to enable in the device.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the EnableDigitalInputs register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.EnableDigitalInputs.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that specifies a set of digital inputs to disable in the device.
    /// </summary>
    [DisplayName("DisableDigitalInputsPayload")]
    [Description("Creates a message payload that specifies a set of digital inputs to disable in the device.")]
    public partial class CreateDisableDigitalInputsPayload
    {
        /// <summary>
        /// Gets or sets the value that specifies a set of digital inputs to disable in the device.
        /// </summary>
        [Description("The value that specifies a set of digital inputs to disable in the device.")]
        public DigitalInputs DisableDigitalInputs { get; set; }

        /// <summary>
        /// Creates a message payload for the DisableDigitalInputs register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public DigitalInputs GetPayload()
        {
            return DisableDigitalInputs;
        }

        /// <summary>
        /// Creates a message that specifies a set of digital inputs to disable in the device.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the DisableDigitalInputs register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.DisableDigitalInputs.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that specifies a set of digital inputs to disable in the device.
    /// </summary>
    [DisplayName("TimestampedDisableDigitalInputsPayload")]
    [Description("Creates a timestamped message payload that specifies a set of digital inputs to disable in the device.")]
    public partial class CreateTimestampedDisableDigitalInputsPayload : CreateDisableDigitalInputsPayload
    {
        /// <summary>
        /// Creates a timestamped message that specifies a set of digital inputs to disable in the device.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the DisableDigitalInputs register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.DisableDigitalInputs.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that configures the operation mode for motor 0.
    /// </summary>
    [DisplayName("Motor0OperationModePayload")]
    [Description("Creates a message payload that configures the operation mode for motor 0.")]
    public partial class CreateMotor0OperationModePayload
    {
        /// <summary>
        /// Gets or sets the value that configures the operation mode for motor 0.
        /// </summary>
        [Description("The value that configures the operation mode for motor 0.")]
        public MotorOperationMode Motor0OperationMode { get; set; }

        /// <summary>
        /// Creates a message payload for the Motor0OperationMode register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public MotorOperationMode GetPayload()
        {
            return Motor0OperationMode;
        }

        /// <summary>
        /// Creates a message that configures the operation mode for motor 0.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor0OperationMode register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor0OperationMode.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that configures the operation mode for motor 0.
    /// </summary>
    [DisplayName("TimestampedMotor0OperationModePayload")]
    [Description("Creates a timestamped message payload that configures the operation mode for motor 0.")]
    public partial class CreateTimestampedMotor0OperationModePayload : CreateMotor0OperationModePayload
    {
        /// <summary>
        /// Creates a timestamped message that configures the operation mode for motor 0.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor0OperationMode register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor0OperationMode.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that configures the operation mode for motor 1.
    /// </summary>
    [DisplayName("Motor1OperationModePayload")]
    [Description("Creates a message payload that configures the operation mode for motor 1.")]
    public partial class CreateMotor1OperationModePayload
    {
        /// <summary>
        /// Gets or sets the value that configures the operation mode for motor 1.
        /// </summary>
        [Description("The value that configures the operation mode for motor 1.")]
        public MotorOperationMode Motor1OperationMode { get; set; }

        /// <summary>
        /// Creates a message payload for the Motor1OperationMode register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public MotorOperationMode GetPayload()
        {
            return Motor1OperationMode;
        }

        /// <summary>
        /// Creates a message that configures the operation mode for motor 1.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor1OperationMode register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor1OperationMode.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that configures the operation mode for motor 1.
    /// </summary>
    [DisplayName("TimestampedMotor1OperationModePayload")]
    [Description("Creates a timestamped message payload that configures the operation mode for motor 1.")]
    public partial class CreateTimestampedMotor1OperationModePayload : CreateMotor1OperationModePayload
    {
        /// <summary>
        /// Creates a timestamped message that configures the operation mode for motor 1.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor1OperationMode register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor1OperationMode.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that configures the operation mode for motor 2.
    /// </summary>
    [DisplayName("Motor2OperationModePayload")]
    [Description("Creates a message payload that configures the operation mode for motor 2.")]
    public partial class CreateMotor2OperationModePayload
    {
        /// <summary>
        /// Gets or sets the value that configures the operation mode for motor 2.
        /// </summary>
        [Description("The value that configures the operation mode for motor 2.")]
        public MotorOperationMode Motor2OperationMode { get; set; }

        /// <summary>
        /// Creates a message payload for the Motor2OperationMode register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public MotorOperationMode GetPayload()
        {
            return Motor2OperationMode;
        }

        /// <summary>
        /// Creates a message that configures the operation mode for motor 2.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor2OperationMode register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor2OperationMode.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that configures the operation mode for motor 2.
    /// </summary>
    [DisplayName("TimestampedMotor2OperationModePayload")]
    [Description("Creates a timestamped message payload that configures the operation mode for motor 2.")]
    public partial class CreateTimestampedMotor2OperationModePayload : CreateMotor2OperationModePayload
    {
        /// <summary>
        /// Creates a timestamped message that configures the operation mode for motor 2.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor2OperationMode register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor2OperationMode.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that configures the operation mode for motor 3.
    /// </summary>
    [DisplayName("Motor3OperationModePayload")]
    [Description("Creates a message payload that configures the operation mode for motor 3.")]
    public partial class CreateMotor3OperationModePayload
    {
        /// <summary>
        /// Gets or sets the value that configures the operation mode for motor 3.
        /// </summary>
        [Description("The value that configures the operation mode for motor 3.")]
        public MotorOperationMode Motor3OperationMode { get; set; }

        /// <summary>
        /// Creates a message payload for the Motor3OperationMode register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public MotorOperationMode GetPayload()
        {
            return Motor3OperationMode;
        }

        /// <summary>
        /// Creates a message that configures the operation mode for motor 3.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor3OperationMode register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor3OperationMode.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that configures the operation mode for motor 3.
    /// </summary>
    [DisplayName("TimestampedMotor3OperationModePayload")]
    [Description("Creates a timestamped message payload that configures the operation mode for motor 3.")]
    public partial class CreateTimestampedMotor3OperationModePayload : CreateMotor3OperationModePayload
    {
        /// <summary>
        /// Creates a timestamped message that configures the operation mode for motor 3.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor3OperationMode register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor3OperationMode.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that configures the microstep resolution for motor 0.
    /// </summary>
    [DisplayName("Motor0MicrostepResolutionPayload")]
    [Description("Creates a message payload that configures the microstep resolution for motor 0.")]
    public partial class CreateMotor0MicrostepResolutionPayload
    {
        /// <summary>
        /// Gets or sets the value that configures the microstep resolution for motor 0.
        /// </summary>
        [Description("The value that configures the microstep resolution for motor 0.")]
        public MicrostepResolution Motor0MicrostepResolution { get; set; }

        /// <summary>
        /// Creates a message payload for the Motor0MicrostepResolution register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public MicrostepResolution GetPayload()
        {
            return Motor0MicrostepResolution;
        }

        /// <summary>
        /// Creates a message that configures the microstep resolution for motor 0.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor0MicrostepResolution register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor0MicrostepResolution.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that configures the microstep resolution for motor 0.
    /// </summary>
    [DisplayName("TimestampedMotor0MicrostepResolutionPayload")]
    [Description("Creates a timestamped message payload that configures the microstep resolution for motor 0.")]
    public partial class CreateTimestampedMotor0MicrostepResolutionPayload : CreateMotor0MicrostepResolutionPayload
    {
        /// <summary>
        /// Creates a timestamped message that configures the microstep resolution for motor 0.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor0MicrostepResolution register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor0MicrostepResolution.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that configures the microstep resolution for motor 1.
    /// </summary>
    [DisplayName("Motor1MicrostepResolutionPayload")]
    [Description("Creates a message payload that configures the microstep resolution for motor 1.")]
    public partial class CreateMotor1MicrostepResolutionPayload
    {
        /// <summary>
        /// Gets or sets the value that configures the microstep resolution for motor 1.
        /// </summary>
        [Description("The value that configures the microstep resolution for motor 1.")]
        public MicrostepResolution Motor1MicrostepResolution { get; set; }

        /// <summary>
        /// Creates a message payload for the Motor1MicrostepResolution register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public MicrostepResolution GetPayload()
        {
            return Motor1MicrostepResolution;
        }

        /// <summary>
        /// Creates a message that configures the microstep resolution for motor 1.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor1MicrostepResolution register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor1MicrostepResolution.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that configures the microstep resolution for motor 1.
    /// </summary>
    [DisplayName("TimestampedMotor1MicrostepResolutionPayload")]
    [Description("Creates a timestamped message payload that configures the microstep resolution for motor 1.")]
    public partial class CreateTimestampedMotor1MicrostepResolutionPayload : CreateMotor1MicrostepResolutionPayload
    {
        /// <summary>
        /// Creates a timestamped message that configures the microstep resolution for motor 1.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor1MicrostepResolution register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor1MicrostepResolution.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that configures the microstep resolution for motor 2.
    /// </summary>
    [DisplayName("Motor2MicrostepResolutionPayload")]
    [Description("Creates a message payload that configures the microstep resolution for motor 2.")]
    public partial class CreateMotor2MicrostepResolutionPayload
    {
        /// <summary>
        /// Gets or sets the value that configures the microstep resolution for motor 2.
        /// </summary>
        [Description("The value that configures the microstep resolution for motor 2.")]
        public MicrostepResolution Motor2MicrostepResolution { get; set; }

        /// <summary>
        /// Creates a message payload for the Motor2MicrostepResolution register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public MicrostepResolution GetPayload()
        {
            return Motor2MicrostepResolution;
        }

        /// <summary>
        /// Creates a message that configures the microstep resolution for motor 2.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor2MicrostepResolution register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor2MicrostepResolution.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that configures the microstep resolution for motor 2.
    /// </summary>
    [DisplayName("TimestampedMotor2MicrostepResolutionPayload")]
    [Description("Creates a timestamped message payload that configures the microstep resolution for motor 2.")]
    public partial class CreateTimestampedMotor2MicrostepResolutionPayload : CreateMotor2MicrostepResolutionPayload
    {
        /// <summary>
        /// Creates a timestamped message that configures the microstep resolution for motor 2.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor2MicrostepResolution register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor2MicrostepResolution.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that configures the microstep resolution for motor 3.
    /// </summary>
    [DisplayName("Motor3MicrostepResolutionPayload")]
    [Description("Creates a message payload that configures the microstep resolution for motor 3.")]
    public partial class CreateMotor3MicrostepResolutionPayload
    {
        /// <summary>
        /// Gets or sets the value that configures the microstep resolution for motor 3.
        /// </summary>
        [Description("The value that configures the microstep resolution for motor 3.")]
        public MicrostepResolution Motor3MicrostepResolution { get; set; }

        /// <summary>
        /// Creates a message payload for the Motor3MicrostepResolution register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public MicrostepResolution GetPayload()
        {
            return Motor3MicrostepResolution;
        }

        /// <summary>
        /// Creates a message that configures the microstep resolution for motor 3.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor3MicrostepResolution register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor3MicrostepResolution.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that configures the microstep resolution for motor 3.
    /// </summary>
    [DisplayName("TimestampedMotor3MicrostepResolutionPayload")]
    [Description("Creates a timestamped message payload that configures the microstep resolution for motor 3.")]
    public partial class CreateTimestampedMotor3MicrostepResolutionPayload : CreateMotor3MicrostepResolutionPayload
    {
        /// <summary>
        /// Creates a timestamped message that configures the microstep resolution for motor 3.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor3MicrostepResolution register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor3MicrostepResolution.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that configures the maximum run RMS current per phase for motor 0.
    /// </summary>
    [DisplayName("Motor0MaximumRunCurrentPayload")]
    [Description("Creates a message payload that configures the maximum run RMS current per phase for motor 0.")]
    public partial class CreateMotor0MaximumRunCurrentPayload
    {
        /// <summary>
        /// Gets or sets the value that configures the maximum run RMS current per phase for motor 0.
        /// </summary>
        [Range(min: 0.139, max: 2.1)]
        [Editor(DesignTypes.NumericUpDownEditor, DesignTypes.UITypeEditor)]
        [Description("The value that configures the maximum run RMS current per phase for motor 0.")]
        public float Motor0MaximumRunCurrent { get; set; } = 0.2F;

        /// <summary>
        /// Creates a message payload for the Motor0MaximumRunCurrent register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public float GetPayload()
        {
            return Motor0MaximumRunCurrent;
        }

        /// <summary>
        /// Creates a message that configures the maximum run RMS current per phase for motor 0.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor0MaximumRunCurrent register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor0MaximumRunCurrent.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that configures the maximum run RMS current per phase for motor 0.
    /// </summary>
    [DisplayName("TimestampedMotor0MaximumRunCurrentPayload")]
    [Description("Creates a timestamped message payload that configures the maximum run RMS current per phase for motor 0.")]
    public partial class CreateTimestampedMotor0MaximumRunCurrentPayload : CreateMotor0MaximumRunCurrentPayload
    {
        /// <summary>
        /// Creates a timestamped message that configures the maximum run RMS current per phase for motor 0.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor0MaximumRunCurrent register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor0MaximumRunCurrent.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that configures the maximum run RMS current per phase for motor 1.
    /// </summary>
    [DisplayName("Motor1MaximumRunCurrentPayload")]
    [Description("Creates a message payload that configures the maximum run RMS current per phase for motor 1.")]
    public partial class CreateMotor1MaximumRunCurrentPayload
    {
        /// <summary>
        /// Gets or sets the value that configures the maximum run RMS current per phase for motor 1.
        /// </summary>
        [Range(min: 0.139, max: 2.1)]
        [Editor(DesignTypes.NumericUpDownEditor, DesignTypes.UITypeEditor)]
        [Description("The value that configures the maximum run RMS current per phase for motor 1.")]
        public float Motor1MaximumRunCurrent { get; set; } = 0.2F;

        /// <summary>
        /// Creates a message payload for the Motor1MaximumRunCurrent register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public float GetPayload()
        {
            return Motor1MaximumRunCurrent;
        }

        /// <summary>
        /// Creates a message that configures the maximum run RMS current per phase for motor 1.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor1MaximumRunCurrent register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor1MaximumRunCurrent.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that configures the maximum run RMS current per phase for motor 1.
    /// </summary>
    [DisplayName("TimestampedMotor1MaximumRunCurrentPayload")]
    [Description("Creates a timestamped message payload that configures the maximum run RMS current per phase for motor 1.")]
    public partial class CreateTimestampedMotor1MaximumRunCurrentPayload : CreateMotor1MaximumRunCurrentPayload
    {
        /// <summary>
        /// Creates a timestamped message that configures the maximum run RMS current per phase for motor 1.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor1MaximumRunCurrent register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor1MaximumRunCurrent.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that configures the maximum run RMS current per phase for motor 2.
    /// </summary>
    [DisplayName("Motor2MaximumRunCurrentPayload")]
    [Description("Creates a message payload that configures the maximum run RMS current per phase for motor 2.")]
    public partial class CreateMotor2MaximumRunCurrentPayload
    {
        /// <summary>
        /// Gets or sets the value that configures the maximum run RMS current per phase for motor 2.
        /// </summary>
        [Range(min: 0.139, max: 2.1)]
        [Editor(DesignTypes.NumericUpDownEditor, DesignTypes.UITypeEditor)]
        [Description("The value that configures the maximum run RMS current per phase for motor 2.")]
        public float Motor2MaximumRunCurrent { get; set; } = 0.2F;

        /// <summary>
        /// Creates a message payload for the Motor2MaximumRunCurrent register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public float GetPayload()
        {
            return Motor2MaximumRunCurrent;
        }

        /// <summary>
        /// Creates a message that configures the maximum run RMS current per phase for motor 2.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor2MaximumRunCurrent register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor2MaximumRunCurrent.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that configures the maximum run RMS current per phase for motor 2.
    /// </summary>
    [DisplayName("TimestampedMotor2MaximumRunCurrentPayload")]
    [Description("Creates a timestamped message payload that configures the maximum run RMS current per phase for motor 2.")]
    public partial class CreateTimestampedMotor2MaximumRunCurrentPayload : CreateMotor2MaximumRunCurrentPayload
    {
        /// <summary>
        /// Creates a timestamped message that configures the maximum run RMS current per phase for motor 2.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor2MaximumRunCurrent register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor2MaximumRunCurrent.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that configures the maximum run RMS current per phase for motor 3.
    /// </summary>
    [DisplayName("Motor3MaximumRunCurrentPayload")]
    [Description("Creates a message payload that configures the maximum run RMS current per phase for motor 3.")]
    public partial class CreateMotor3MaximumRunCurrentPayload
    {
        /// <summary>
        /// Gets or sets the value that configures the maximum run RMS current per phase for motor 3.
        /// </summary>
        [Range(min: 0.139, max: 2.1)]
        [Editor(DesignTypes.NumericUpDownEditor, DesignTypes.UITypeEditor)]
        [Description("The value that configures the maximum run RMS current per phase for motor 3.")]
        public float Motor3MaximumRunCurrent { get; set; } = 0.2F;

        /// <summary>
        /// Creates a message payload for the Motor3MaximumRunCurrent register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public float GetPayload()
        {
            return Motor3MaximumRunCurrent;
        }

        /// <summary>
        /// Creates a message that configures the maximum run RMS current per phase for motor 3.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor3MaximumRunCurrent register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor3MaximumRunCurrent.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that configures the maximum run RMS current per phase for motor 3.
    /// </summary>
    [DisplayName("TimestampedMotor3MaximumRunCurrentPayload")]
    [Description("Creates a timestamped message payload that configures the maximum run RMS current per phase for motor 3.")]
    public partial class CreateTimestampedMotor3MaximumRunCurrentPayload : CreateMotor3MaximumRunCurrentPayload
    {
        /// <summary>
        /// Creates a timestamped message that configures the maximum run RMS current per phase for motor 3.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor3MaximumRunCurrent register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor3MaximumRunCurrent.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that configures the hold current reduction for motor 0.
    /// </summary>
    [DisplayName("Motor0HoldCurrentReductionPayload")]
    [Description("Creates a message payload that configures the hold current reduction for motor 0.")]
    public partial class CreateMotor0HoldCurrentReductionPayload
    {
        /// <summary>
        /// Gets or sets the value that configures the hold current reduction for motor 0.
        /// </summary>
        [Description("The value that configures the hold current reduction for motor 0.")]
        public HoldCurrentReduction Motor0HoldCurrentReduction { get; set; }

        /// <summary>
        /// Creates a message payload for the Motor0HoldCurrentReduction register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public HoldCurrentReduction GetPayload()
        {
            return Motor0HoldCurrentReduction;
        }

        /// <summary>
        /// Creates a message that configures the hold current reduction for motor 0.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor0HoldCurrentReduction register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor0HoldCurrentReduction.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that configures the hold current reduction for motor 0.
    /// </summary>
    [DisplayName("TimestampedMotor0HoldCurrentReductionPayload")]
    [Description("Creates a timestamped message payload that configures the hold current reduction for motor 0.")]
    public partial class CreateTimestampedMotor0HoldCurrentReductionPayload : CreateMotor0HoldCurrentReductionPayload
    {
        /// <summary>
        /// Creates a timestamped message that configures the hold current reduction for motor 0.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor0HoldCurrentReduction register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor0HoldCurrentReduction.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that configures the hold current reduction for motor 1.
    /// </summary>
    [DisplayName("Motor1HoldCurrentReductionPayload")]
    [Description("Creates a message payload that configures the hold current reduction for motor 1.")]
    public partial class CreateMotor1HoldCurrentReductionPayload
    {
        /// <summary>
        /// Gets or sets the value that configures the hold current reduction for motor 1.
        /// </summary>
        [Description("The value that configures the hold current reduction for motor 1.")]
        public HoldCurrentReduction Motor1HoldCurrentReduction { get; set; }

        /// <summary>
        /// Creates a message payload for the Motor1HoldCurrentReduction register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public HoldCurrentReduction GetPayload()
        {
            return Motor1HoldCurrentReduction;
        }

        /// <summary>
        /// Creates a message that configures the hold current reduction for motor 1.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor1HoldCurrentReduction register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor1HoldCurrentReduction.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that configures the hold current reduction for motor 1.
    /// </summary>
    [DisplayName("TimestampedMotor1HoldCurrentReductionPayload")]
    [Description("Creates a timestamped message payload that configures the hold current reduction for motor 1.")]
    public partial class CreateTimestampedMotor1HoldCurrentReductionPayload : CreateMotor1HoldCurrentReductionPayload
    {
        /// <summary>
        /// Creates a timestamped message that configures the hold current reduction for motor 1.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor1HoldCurrentReduction register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor1HoldCurrentReduction.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that configures the hold current reduction for motor 2.
    /// </summary>
    [DisplayName("Motor2HoldCurrentReductionPayload")]
    [Description("Creates a message payload that configures the hold current reduction for motor 2.")]
    public partial class CreateMotor2HoldCurrentReductionPayload
    {
        /// <summary>
        /// Gets or sets the value that configures the hold current reduction for motor 2.
        /// </summary>
        [Description("The value that configures the hold current reduction for motor 2.")]
        public HoldCurrentReduction Motor2HoldCurrentReduction { get; set; }

        /// <summary>
        /// Creates a message payload for the Motor2HoldCurrentReduction register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public HoldCurrentReduction GetPayload()
        {
            return Motor2HoldCurrentReduction;
        }

        /// <summary>
        /// Creates a message that configures the hold current reduction for motor 2.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor2HoldCurrentReduction register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor2HoldCurrentReduction.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that configures the hold current reduction for motor 2.
    /// </summary>
    [DisplayName("TimestampedMotor2HoldCurrentReductionPayload")]
    [Description("Creates a timestamped message payload that configures the hold current reduction for motor 2.")]
    public partial class CreateTimestampedMotor2HoldCurrentReductionPayload : CreateMotor2HoldCurrentReductionPayload
    {
        /// <summary>
        /// Creates a timestamped message that configures the hold current reduction for motor 2.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor2HoldCurrentReduction register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor2HoldCurrentReduction.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that configures the hold current reduction for motor 3.
    /// </summary>
    [DisplayName("Motor3HoldCurrentReductionPayload")]
    [Description("Creates a message payload that configures the hold current reduction for motor 3.")]
    public partial class CreateMotor3HoldCurrentReductionPayload
    {
        /// <summary>
        /// Gets or sets the value that configures the hold current reduction for motor 3.
        /// </summary>
        [Description("The value that configures the hold current reduction for motor 3.")]
        public HoldCurrentReduction Motor3HoldCurrentReduction { get; set; }

        /// <summary>
        /// Creates a message payload for the Motor3HoldCurrentReduction register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public HoldCurrentReduction GetPayload()
        {
            return Motor3HoldCurrentReduction;
        }

        /// <summary>
        /// Creates a message that configures the hold current reduction for motor 3.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor3HoldCurrentReduction register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor3HoldCurrentReduction.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that configures the hold current reduction for motor 3.
    /// </summary>
    [DisplayName("TimestampedMotor3HoldCurrentReductionPayload")]
    [Description("Creates a timestamped message payload that configures the hold current reduction for motor 3.")]
    public partial class CreateTimestampedMotor3HoldCurrentReductionPayload : CreateMotor3HoldCurrentReductionPayload
    {
        /// <summary>
        /// Creates a timestamped message that configures the hold current reduction for motor 3.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor3HoldCurrentReduction register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor3HoldCurrentReduction.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that configures the time between step motor pulses (us) when running at nominal speed for motor 0. This is the cruise speed of the trapezoidal profile. The range is 10 to 16000 us (firmware 0.9 allowed 100 to 20000); the upper limit is the 16-bit pulse timer at 0.25 us resolution.
    /// </summary>
    [DisplayName("Motor0StepIntervalPayload")]
    [Description("Creates a message payload that configures the time between step motor pulses (us) when running at nominal speed for motor 0. This is the cruise speed of the trapezoidal profile. The range is 10 to 16000 us (firmware 0.9 allowed 100 to 20000); the upper limit is the 16-bit pulse timer at 0.25 us resolution.")]
    public partial class CreateMotor0StepIntervalPayload
    {
        /// <summary>
        /// Gets or sets the value that configures the time between step motor pulses (us) when running at nominal speed for motor 0. This is the cruise speed of the trapezoidal profile. The range is 10 to 16000 us (firmware 0.9 allowed 100 to 20000); the upper limit is the 16-bit pulse timer at 0.25 us resolution.
        /// </summary>
        [Range(min: 10, max: 16000)]
        [Editor(DesignTypes.NumericUpDownEditor, DesignTypes.UITypeEditor)]
        [Description("The value that configures the time between step motor pulses (us) when running at nominal speed for motor 0. This is the cruise speed of the trapezoidal profile. The range is 10 to 16000 us (firmware 0.9 allowed 100 to 20000); the upper limit is the 16-bit pulse timer at 0.25 us resolution.")]
        public ushort Motor0StepInterval { get; set; } = 250;

        /// <summary>
        /// Creates a message payload for the Motor0StepInterval register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public ushort GetPayload()
        {
            return Motor0StepInterval;
        }

        /// <summary>
        /// Creates a message that configures the time between step motor pulses (us) when running at nominal speed for motor 0. This is the cruise speed of the trapezoidal profile. The range is 10 to 16000 us (firmware 0.9 allowed 100 to 20000); the upper limit is the 16-bit pulse timer at 0.25 us resolution.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor0StepInterval register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor0StepInterval.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that configures the time between step motor pulses (us) when running at nominal speed for motor 0. This is the cruise speed of the trapezoidal profile. The range is 10 to 16000 us (firmware 0.9 allowed 100 to 20000); the upper limit is the 16-bit pulse timer at 0.25 us resolution.
    /// </summary>
    [DisplayName("TimestampedMotor0StepIntervalPayload")]
    [Description("Creates a timestamped message payload that configures the time between step motor pulses (us) when running at nominal speed for motor 0. This is the cruise speed of the trapezoidal profile. The range is 10 to 16000 us (firmware 0.9 allowed 100 to 20000); the upper limit is the 16-bit pulse timer at 0.25 us resolution.")]
    public partial class CreateTimestampedMotor0StepIntervalPayload : CreateMotor0StepIntervalPayload
    {
        /// <summary>
        /// Creates a timestamped message that configures the time between step motor pulses (us) when running at nominal speed for motor 0. This is the cruise speed of the trapezoidal profile. The range is 10 to 16000 us (firmware 0.9 allowed 100 to 20000); the upper limit is the 16-bit pulse timer at 0.25 us resolution.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor0StepInterval register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor0StepInterval.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that configures the time between step motor pulses (us) when running at nominal speed for motor 1.
    /// </summary>
    [DisplayName("Motor1StepIntervalPayload")]
    [Description("Creates a message payload that configures the time between step motor pulses (us) when running at nominal speed for motor 1.")]
    public partial class CreateMotor1StepIntervalPayload
    {
        /// <summary>
        /// Gets or sets the value that configures the time between step motor pulses (us) when running at nominal speed for motor 1.
        /// </summary>
        [Range(min: 10, max: 16000)]
        [Editor(DesignTypes.NumericUpDownEditor, DesignTypes.UITypeEditor)]
        [Description("The value that configures the time between step motor pulses (us) when running at nominal speed for motor 1.")]
        public ushort Motor1StepInterval { get; set; } = 250;

        /// <summary>
        /// Creates a message payload for the Motor1StepInterval register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public ushort GetPayload()
        {
            return Motor1StepInterval;
        }

        /// <summary>
        /// Creates a message that configures the time between step motor pulses (us) when running at nominal speed for motor 1.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor1StepInterval register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor1StepInterval.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that configures the time between step motor pulses (us) when running at nominal speed for motor 1.
    /// </summary>
    [DisplayName("TimestampedMotor1StepIntervalPayload")]
    [Description("Creates a timestamped message payload that configures the time between step motor pulses (us) when running at nominal speed for motor 1.")]
    public partial class CreateTimestampedMotor1StepIntervalPayload : CreateMotor1StepIntervalPayload
    {
        /// <summary>
        /// Creates a timestamped message that configures the time between step motor pulses (us) when running at nominal speed for motor 1.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor1StepInterval register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor1StepInterval.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that configures the time between step motor pulses (us) when running at nominal speed for motor 2.
    /// </summary>
    [DisplayName("Motor2StepIntervalPayload")]
    [Description("Creates a message payload that configures the time between step motor pulses (us) when running at nominal speed for motor 2.")]
    public partial class CreateMotor2StepIntervalPayload
    {
        /// <summary>
        /// Gets or sets the value that configures the time between step motor pulses (us) when running at nominal speed for motor 2.
        /// </summary>
        [Range(min: 10, max: 16000)]
        [Editor(DesignTypes.NumericUpDownEditor, DesignTypes.UITypeEditor)]
        [Description("The value that configures the time between step motor pulses (us) when running at nominal speed for motor 2.")]
        public ushort Motor2StepInterval { get; set; } = 250;

        /// <summary>
        /// Creates a message payload for the Motor2StepInterval register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public ushort GetPayload()
        {
            return Motor2StepInterval;
        }

        /// <summary>
        /// Creates a message that configures the time between step motor pulses (us) when running at nominal speed for motor 2.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor2StepInterval register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor2StepInterval.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that configures the time between step motor pulses (us) when running at nominal speed for motor 2.
    /// </summary>
    [DisplayName("TimestampedMotor2StepIntervalPayload")]
    [Description("Creates a timestamped message payload that configures the time between step motor pulses (us) when running at nominal speed for motor 2.")]
    public partial class CreateTimestampedMotor2StepIntervalPayload : CreateMotor2StepIntervalPayload
    {
        /// <summary>
        /// Creates a timestamped message that configures the time between step motor pulses (us) when running at nominal speed for motor 2.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor2StepInterval register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor2StepInterval.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that configures the time between step motor pulses (us) when running at nominal speed for motor 3.
    /// </summary>
    [DisplayName("Motor3StepIntervalPayload")]
    [Description("Creates a message payload that configures the time between step motor pulses (us) when running at nominal speed for motor 3.")]
    public partial class CreateMotor3StepIntervalPayload
    {
        /// <summary>
        /// Gets or sets the value that configures the time between step motor pulses (us) when running at nominal speed for motor 3.
        /// </summary>
        [Range(min: 10, max: 16000)]
        [Editor(DesignTypes.NumericUpDownEditor, DesignTypes.UITypeEditor)]
        [Description("The value that configures the time between step motor pulses (us) when running at nominal speed for motor 3.")]
        public ushort Motor3StepInterval { get; set; } = 250;

        /// <summary>
        /// Creates a message payload for the Motor3StepInterval register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public ushort GetPayload()
        {
            return Motor3StepInterval;
        }

        /// <summary>
        /// Creates a message that configures the time between step motor pulses (us) when running at nominal speed for motor 3.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor3StepInterval register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor3StepInterval.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that configures the time between step motor pulses (us) when running at nominal speed for motor 3.
    /// </summary>
    [DisplayName("TimestampedMotor3StepIntervalPayload")]
    [Description("Creates a timestamped message payload that configures the time between step motor pulses (us) when running at nominal speed for motor 3.")]
    public partial class CreateTimestampedMotor3StepIntervalPayload : CreateMotor3StepIntervalPayload
    {
        /// <summary>
        /// Creates a timestamped message that configures the time between step motor pulses (us) when running at nominal speed for motor 3.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor3StepInterval register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor3StepInterval.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that configures the time between step motor pulses (us) used when starting or stopping a movement for motor 0. This is the start/stop speed of the trapezoidal profile. The range is 10 to 16000 us (firmware 0.9 allowed 100 to 20000); the upper limit is the 16-bit pulse timer at 0.25 us resolution.
    /// </summary>
    [DisplayName("Motor0MaximumStepIntervalPayload")]
    [Description("Creates a message payload that configures the time between step motor pulses (us) used when starting or stopping a movement for motor 0. This is the start/stop speed of the trapezoidal profile. The range is 10 to 16000 us (firmware 0.9 allowed 100 to 20000); the upper limit is the 16-bit pulse timer at 0.25 us resolution.")]
    public partial class CreateMotor0MaximumStepIntervalPayload
    {
        /// <summary>
        /// Gets or sets the value that configures the time between step motor pulses (us) used when starting or stopping a movement for motor 0. This is the start/stop speed of the trapezoidal profile. The range is 10 to 16000 us (firmware 0.9 allowed 100 to 20000); the upper limit is the 16-bit pulse timer at 0.25 us resolution.
        /// </summary>
        [Range(min: 10, max: 16000)]
        [Editor(DesignTypes.NumericUpDownEditor, DesignTypes.UITypeEditor)]
        [Description("The value that configures the time between step motor pulses (us) used when starting or stopping a movement for motor 0. This is the start/stop speed of the trapezoidal profile. The range is 10 to 16000 us (firmware 0.9 allowed 100 to 20000); the upper limit is the 16-bit pulse timer at 0.25 us resolution.")]
        public ushort Motor0MaximumStepInterval { get; set; } = 2000;

        /// <summary>
        /// Creates a message payload for the Motor0MaximumStepInterval register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public ushort GetPayload()
        {
            return Motor0MaximumStepInterval;
        }

        /// <summary>
        /// Creates a message that configures the time between step motor pulses (us) used when starting or stopping a movement for motor 0. This is the start/stop speed of the trapezoidal profile. The range is 10 to 16000 us (firmware 0.9 allowed 100 to 20000); the upper limit is the 16-bit pulse timer at 0.25 us resolution.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor0MaximumStepInterval register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor0MaximumStepInterval.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that configures the time between step motor pulses (us) used when starting or stopping a movement for motor 0. This is the start/stop speed of the trapezoidal profile. The range is 10 to 16000 us (firmware 0.9 allowed 100 to 20000); the upper limit is the 16-bit pulse timer at 0.25 us resolution.
    /// </summary>
    [DisplayName("TimestampedMotor0MaximumStepIntervalPayload")]
    [Description("Creates a timestamped message payload that configures the time between step motor pulses (us) used when starting or stopping a movement for motor 0. This is the start/stop speed of the trapezoidal profile. The range is 10 to 16000 us (firmware 0.9 allowed 100 to 20000); the upper limit is the 16-bit pulse timer at 0.25 us resolution.")]
    public partial class CreateTimestampedMotor0MaximumStepIntervalPayload : CreateMotor0MaximumStepIntervalPayload
    {
        /// <summary>
        /// Creates a timestamped message that configures the time between step motor pulses (us) used when starting or stopping a movement for motor 0. This is the start/stop speed of the trapezoidal profile. The range is 10 to 16000 us (firmware 0.9 allowed 100 to 20000); the upper limit is the 16-bit pulse timer at 0.25 us resolution.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor0MaximumStepInterval register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor0MaximumStepInterval.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that configures the time between step motor pulses (us) used when starting or stopping a movement for motor 1.
    /// </summary>
    [DisplayName("Motor1MaximumStepIntervalPayload")]
    [Description("Creates a message payload that configures the time between step motor pulses (us) used when starting or stopping a movement for motor 1.")]
    public partial class CreateMotor1MaximumStepIntervalPayload
    {
        /// <summary>
        /// Gets or sets the value that configures the time between step motor pulses (us) used when starting or stopping a movement for motor 1.
        /// </summary>
        [Range(min: 10, max: 16000)]
        [Editor(DesignTypes.NumericUpDownEditor, DesignTypes.UITypeEditor)]
        [Description("The value that configures the time between step motor pulses (us) used when starting or stopping a movement for motor 1.")]
        public ushort Motor1MaximumStepInterval { get; set; } = 2000;

        /// <summary>
        /// Creates a message payload for the Motor1MaximumStepInterval register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public ushort GetPayload()
        {
            return Motor1MaximumStepInterval;
        }

        /// <summary>
        /// Creates a message that configures the time between step motor pulses (us) used when starting or stopping a movement for motor 1.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor1MaximumStepInterval register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor1MaximumStepInterval.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that configures the time between step motor pulses (us) used when starting or stopping a movement for motor 1.
    /// </summary>
    [DisplayName("TimestampedMotor1MaximumStepIntervalPayload")]
    [Description("Creates a timestamped message payload that configures the time between step motor pulses (us) used when starting or stopping a movement for motor 1.")]
    public partial class CreateTimestampedMotor1MaximumStepIntervalPayload : CreateMotor1MaximumStepIntervalPayload
    {
        /// <summary>
        /// Creates a timestamped message that configures the time between step motor pulses (us) used when starting or stopping a movement for motor 1.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor1MaximumStepInterval register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor1MaximumStepInterval.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that configures the time between step motor pulses (us) used when starting or stopping a movement for motor 2.
    /// </summary>
    [DisplayName("Motor2MaximumStepIntervalPayload")]
    [Description("Creates a message payload that configures the time between step motor pulses (us) used when starting or stopping a movement for motor 2.")]
    public partial class CreateMotor2MaximumStepIntervalPayload
    {
        /// <summary>
        /// Gets or sets the value that configures the time between step motor pulses (us) used when starting or stopping a movement for motor 2.
        /// </summary>
        [Range(min: 10, max: 16000)]
        [Editor(DesignTypes.NumericUpDownEditor, DesignTypes.UITypeEditor)]
        [Description("The value that configures the time between step motor pulses (us) used when starting or stopping a movement for motor 2.")]
        public ushort Motor2MaximumStepInterval { get; set; } = 2000;

        /// <summary>
        /// Creates a message payload for the Motor2MaximumStepInterval register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public ushort GetPayload()
        {
            return Motor2MaximumStepInterval;
        }

        /// <summary>
        /// Creates a message that configures the time between step motor pulses (us) used when starting or stopping a movement for motor 2.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor2MaximumStepInterval register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor2MaximumStepInterval.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that configures the time between step motor pulses (us) used when starting or stopping a movement for motor 2.
    /// </summary>
    [DisplayName("TimestampedMotor2MaximumStepIntervalPayload")]
    [Description("Creates a timestamped message payload that configures the time between step motor pulses (us) used when starting or stopping a movement for motor 2.")]
    public partial class CreateTimestampedMotor2MaximumStepIntervalPayload : CreateMotor2MaximumStepIntervalPayload
    {
        /// <summary>
        /// Creates a timestamped message that configures the time between step motor pulses (us) used when starting or stopping a movement for motor 2.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor2MaximumStepInterval register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor2MaximumStepInterval.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that configures the time between step motor pulses (us) used when starting or stopping a movement for motor 3.
    /// </summary>
    [DisplayName("Motor3MaximumStepIntervalPayload")]
    [Description("Creates a message payload that configures the time between step motor pulses (us) used when starting or stopping a movement for motor 3.")]
    public partial class CreateMotor3MaximumStepIntervalPayload
    {
        /// <summary>
        /// Gets or sets the value that configures the time between step motor pulses (us) used when starting or stopping a movement for motor 3.
        /// </summary>
        [Range(min: 10, max: 16000)]
        [Editor(DesignTypes.NumericUpDownEditor, DesignTypes.UITypeEditor)]
        [Description("The value that configures the time between step motor pulses (us) used when starting or stopping a movement for motor 3.")]
        public ushort Motor3MaximumStepInterval { get; set; } = 2000;

        /// <summary>
        /// Creates a message payload for the Motor3MaximumStepInterval register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public ushort GetPayload()
        {
            return Motor3MaximumStepInterval;
        }

        /// <summary>
        /// Creates a message that configures the time between step motor pulses (us) used when starting or stopping a movement for motor 3.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor3MaximumStepInterval register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor3MaximumStepInterval.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that configures the time between step motor pulses (us) used when starting or stopping a movement for motor 3.
    /// </summary>
    [DisplayName("TimestampedMotor3MaximumStepIntervalPayload")]
    [Description("Creates a timestamped message payload that configures the time between step motor pulses (us) used when starting or stopping a movement for motor 3.")]
    public partial class CreateTimestampedMotor3MaximumStepIntervalPayload : CreateMotor3MaximumStepIntervalPayload
    {
        /// <summary>
        /// Creates a timestamped message that configures the time between step motor pulses (us) used when starting or stopping a movement for motor 3.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor3MaximumStepInterval register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor3MaximumStepInterval.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that deprecated since firmware 1.0, kept for compatibility. Writing this register sets Motor0Acceleration to the constant acceleration that reproduces the duration of the old ramp (which removed this many microseconds from the pulse interval on every pulse). Prefer Motor0Acceleration.
    /// </summary>
    [DisplayName("Motor0StepAccelerationIntervalPayload")]
    [Description("Creates a message payload that deprecated since firmware 1.0, kept for compatibility. Writing this register sets Motor0Acceleration to the constant acceleration that reproduces the duration of the old ramp (which removed this many microseconds from the pulse interval on every pulse). Prefer Motor0Acceleration.")]
    public partial class CreateMotor0StepAccelerationIntervalPayload
    {
        /// <summary>
        /// Gets or sets the value that deprecated since firmware 1.0, kept for compatibility. Writing this register sets Motor0Acceleration to the constant acceleration that reproduces the duration of the old ramp (which removed this many microseconds from the pulse interval on every pulse). Prefer Motor0Acceleration.
        /// </summary>
        [Range(min: 2, max: 2000)]
        [Editor(DesignTypes.NumericUpDownEditor, DesignTypes.UITypeEditor)]
        [Description("The value that deprecated since firmware 1.0, kept for compatibility. Writing this register sets Motor0Acceleration to the constant acceleration that reproduces the duration of the old ramp (which removed this many microseconds from the pulse interval on every pulse). Prefer Motor0Acceleration.")]
        public ushort Motor0StepAccelerationInterval { get; set; } = 10;

        /// <summary>
        /// Creates a message payload for the Motor0StepAccelerationInterval register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public ushort GetPayload()
        {
            return Motor0StepAccelerationInterval;
        }

        /// <summary>
        /// Creates a message that deprecated since firmware 1.0, kept for compatibility. Writing this register sets Motor0Acceleration to the constant acceleration that reproduces the duration of the old ramp (which removed this many microseconds from the pulse interval on every pulse). Prefer Motor0Acceleration.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor0StepAccelerationInterval register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor0StepAccelerationInterval.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that deprecated since firmware 1.0, kept for compatibility. Writing this register sets Motor0Acceleration to the constant acceleration that reproduces the duration of the old ramp (which removed this many microseconds from the pulse interval on every pulse). Prefer Motor0Acceleration.
    /// </summary>
    [DisplayName("TimestampedMotor0StepAccelerationIntervalPayload")]
    [Description("Creates a timestamped message payload that deprecated since firmware 1.0, kept for compatibility. Writing this register sets Motor0Acceleration to the constant acceleration that reproduces the duration of the old ramp (which removed this many microseconds from the pulse interval on every pulse). Prefer Motor0Acceleration.")]
    public partial class CreateTimestampedMotor0StepAccelerationIntervalPayload : CreateMotor0StepAccelerationIntervalPayload
    {
        /// <summary>
        /// Creates a timestamped message that deprecated since firmware 1.0, kept for compatibility. Writing this register sets Motor0Acceleration to the constant acceleration that reproduces the duration of the old ramp (which removed this many microseconds from the pulse interval on every pulse). Prefer Motor0Acceleration.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor0StepAccelerationInterval register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor0StepAccelerationInterval.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that deprecated since firmware 1.0, see Motor0StepAccelerationInterval. Prefer Motor1Acceleration.
    /// </summary>
    [DisplayName("Motor1StepAccelerationIntervalPayload")]
    [Description("Creates a message payload that deprecated since firmware 1.0, see Motor0StepAccelerationInterval. Prefer Motor1Acceleration.")]
    public partial class CreateMotor1StepAccelerationIntervalPayload
    {
        /// <summary>
        /// Gets or sets the value that deprecated since firmware 1.0, see Motor0StepAccelerationInterval. Prefer Motor1Acceleration.
        /// </summary>
        [Range(min: 2, max: 2000)]
        [Editor(DesignTypes.NumericUpDownEditor, DesignTypes.UITypeEditor)]
        [Description("The value that deprecated since firmware 1.0, see Motor0StepAccelerationInterval. Prefer Motor1Acceleration.")]
        public ushort Motor1StepAccelerationInterval { get; set; } = 10;

        /// <summary>
        /// Creates a message payload for the Motor1StepAccelerationInterval register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public ushort GetPayload()
        {
            return Motor1StepAccelerationInterval;
        }

        /// <summary>
        /// Creates a message that deprecated since firmware 1.0, see Motor0StepAccelerationInterval. Prefer Motor1Acceleration.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor1StepAccelerationInterval register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor1StepAccelerationInterval.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that deprecated since firmware 1.0, see Motor0StepAccelerationInterval. Prefer Motor1Acceleration.
    /// </summary>
    [DisplayName("TimestampedMotor1StepAccelerationIntervalPayload")]
    [Description("Creates a timestamped message payload that deprecated since firmware 1.0, see Motor0StepAccelerationInterval. Prefer Motor1Acceleration.")]
    public partial class CreateTimestampedMotor1StepAccelerationIntervalPayload : CreateMotor1StepAccelerationIntervalPayload
    {
        /// <summary>
        /// Creates a timestamped message that deprecated since firmware 1.0, see Motor0StepAccelerationInterval. Prefer Motor1Acceleration.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor1StepAccelerationInterval register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor1StepAccelerationInterval.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that deprecated since firmware 1.0, see Motor0StepAccelerationInterval. Prefer Motor2Acceleration.
    /// </summary>
    [DisplayName("Motor2StepAccelerationIntervalPayload")]
    [Description("Creates a message payload that deprecated since firmware 1.0, see Motor0StepAccelerationInterval. Prefer Motor2Acceleration.")]
    public partial class CreateMotor2StepAccelerationIntervalPayload
    {
        /// <summary>
        /// Gets or sets the value that deprecated since firmware 1.0, see Motor0StepAccelerationInterval. Prefer Motor2Acceleration.
        /// </summary>
        [Range(min: 2, max: 2000)]
        [Editor(DesignTypes.NumericUpDownEditor, DesignTypes.UITypeEditor)]
        [Description("The value that deprecated since firmware 1.0, see Motor0StepAccelerationInterval. Prefer Motor2Acceleration.")]
        public ushort Motor2StepAccelerationInterval { get; set; } = 10;

        /// <summary>
        /// Creates a message payload for the Motor2StepAccelerationInterval register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public ushort GetPayload()
        {
            return Motor2StepAccelerationInterval;
        }

        /// <summary>
        /// Creates a message that deprecated since firmware 1.0, see Motor0StepAccelerationInterval. Prefer Motor2Acceleration.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor2StepAccelerationInterval register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor2StepAccelerationInterval.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that deprecated since firmware 1.0, see Motor0StepAccelerationInterval. Prefer Motor2Acceleration.
    /// </summary>
    [DisplayName("TimestampedMotor2StepAccelerationIntervalPayload")]
    [Description("Creates a timestamped message payload that deprecated since firmware 1.0, see Motor0StepAccelerationInterval. Prefer Motor2Acceleration.")]
    public partial class CreateTimestampedMotor2StepAccelerationIntervalPayload : CreateMotor2StepAccelerationIntervalPayload
    {
        /// <summary>
        /// Creates a timestamped message that deprecated since firmware 1.0, see Motor0StepAccelerationInterval. Prefer Motor2Acceleration.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor2StepAccelerationInterval register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor2StepAccelerationInterval.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that deprecated since firmware 1.0, see Motor0StepAccelerationInterval. Prefer Motor3Acceleration.
    /// </summary>
    [DisplayName("Motor3StepAccelerationIntervalPayload")]
    [Description("Creates a message payload that deprecated since firmware 1.0, see Motor0StepAccelerationInterval. Prefer Motor3Acceleration.")]
    public partial class CreateMotor3StepAccelerationIntervalPayload
    {
        /// <summary>
        /// Gets or sets the value that deprecated since firmware 1.0, see Motor0StepAccelerationInterval. Prefer Motor3Acceleration.
        /// </summary>
        [Range(min: 2, max: 2000)]
        [Editor(DesignTypes.NumericUpDownEditor, DesignTypes.UITypeEditor)]
        [Description("The value that deprecated since firmware 1.0, see Motor0StepAccelerationInterval. Prefer Motor3Acceleration.")]
        public ushort Motor3StepAccelerationInterval { get; set; } = 10;

        /// <summary>
        /// Creates a message payload for the Motor3StepAccelerationInterval register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public ushort GetPayload()
        {
            return Motor3StepAccelerationInterval;
        }

        /// <summary>
        /// Creates a message that deprecated since firmware 1.0, see Motor0StepAccelerationInterval. Prefer Motor3Acceleration.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor3StepAccelerationInterval register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor3StepAccelerationInterval.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that deprecated since firmware 1.0, see Motor0StepAccelerationInterval. Prefer Motor3Acceleration.
    /// </summary>
    [DisplayName("TimestampedMotor3StepAccelerationIntervalPayload")]
    [Description("Creates a timestamped message payload that deprecated since firmware 1.0, see Motor0StepAccelerationInterval. Prefer Motor3Acceleration.")]
    public partial class CreateTimestampedMotor3StepAccelerationIntervalPayload : CreateMotor3StepAccelerationIntervalPayload
    {
        /// <summary>
        /// Creates a timestamped message that deprecated since firmware 1.0, see Motor0StepAccelerationInterval. Prefer Motor3Acceleration.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor3StepAccelerationInterval register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor3StepAccelerationInterval.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that configures the operation mode of the quadrature encoder.
    /// </summary>
    [DisplayName("EncoderModePayload")]
    [Description("Creates a message payload that configures the operation mode of the quadrature encoder.")]
    public partial class CreateEncoderModePayload
    {
        /// <summary>
        /// Gets or sets the value that configures the operation mode of the quadrature encoder.
        /// </summary>
        [Description("The value that configures the operation mode of the quadrature encoder.")]
        public EncoderModeConfig EncoderMode { get; set; }

        /// <summary>
        /// Creates a message payload for the EncoderMode register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public EncoderModeConfig GetPayload()
        {
            return EncoderMode;
        }

        /// <summary>
        /// Creates a message that configures the operation mode of the quadrature encoder.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the EncoderMode register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.EncoderMode.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that configures the operation mode of the quadrature encoder.
    /// </summary>
    [DisplayName("TimestampedEncoderModePayload")]
    [Description("Creates a timestamped message payload that configures the operation mode of the quadrature encoder.")]
    public partial class CreateTimestampedEncoderModePayload : CreateEncoderModePayload
    {
        /// <summary>
        /// Creates a timestamped message that configures the operation mode of the quadrature encoder.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the EncoderMode register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.EncoderMode.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that configures the sampling rate of the quadrature encoder event.
    /// </summary>
    [DisplayName("EncoderSamplingRatePayload")]
    [Description("Creates a message payload that configures the sampling rate of the quadrature encoder event.")]
    public partial class CreateEncoderSamplingRatePayload
    {
        /// <summary>
        /// Gets or sets the value that configures the sampling rate of the quadrature encoder event.
        /// </summary>
        [Description("The value that configures the sampling rate of the quadrature encoder event.")]
        public EncoderSamplingRateConfig EncoderSamplingRate { get; set; }

        /// <summary>
        /// Creates a message payload for the EncoderSamplingRate register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public EncoderSamplingRateConfig GetPayload()
        {
            return EncoderSamplingRate;
        }

        /// <summary>
        /// Creates a message that configures the sampling rate of the quadrature encoder event.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the EncoderSamplingRate register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.EncoderSamplingRate.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that configures the sampling rate of the quadrature encoder event.
    /// </summary>
    [DisplayName("TimestampedEncoderSamplingRatePayload")]
    [Description("Creates a timestamped message payload that configures the sampling rate of the quadrature encoder event.")]
    public partial class CreateTimestampedEncoderSamplingRatePayload : CreateEncoderSamplingRatePayload
    {
        /// <summary>
        /// Creates a timestamped message that configures the sampling rate of the quadrature encoder event.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the EncoderSamplingRate register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.EncoderSamplingRate.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that configures the operation mode for digital input 0.
    /// </summary>
    [DisplayName("Input0OpModePayload")]
    [Description("Creates a message payload that configures the operation mode for digital input 0.")]
    public partial class CreateInput0OpModePayload
    {
        /// <summary>
        /// Gets or sets the value that configures the operation mode for digital input 0.
        /// </summary>
        [Description("The value that configures the operation mode for digital input 0.")]
        public InputOpModeConfig Input0OpMode { get; set; }

        /// <summary>
        /// Creates a message payload for the Input0OpMode register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public InputOpModeConfig GetPayload()
        {
            return Input0OpMode;
        }

        /// <summary>
        /// Creates a message that configures the operation mode for digital input 0.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Input0OpMode register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Input0OpMode.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that configures the operation mode for digital input 0.
    /// </summary>
    [DisplayName("TimestampedInput0OpModePayload")]
    [Description("Creates a timestamped message payload that configures the operation mode for digital input 0.")]
    public partial class CreateTimestampedInput0OpModePayload : CreateInput0OpModePayload
    {
        /// <summary>
        /// Creates a timestamped message that configures the operation mode for digital input 0.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Input0OpMode register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Input0OpMode.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that configures the operation mode for digital input 1.
    /// </summary>
    [DisplayName("Input1OpModePayload")]
    [Description("Creates a message payload that configures the operation mode for digital input 1.")]
    public partial class CreateInput1OpModePayload
    {
        /// <summary>
        /// Gets or sets the value that configures the operation mode for digital input 1.
        /// </summary>
        [Description("The value that configures the operation mode for digital input 1.")]
        public InputOpModeConfig Input1OpMode { get; set; }

        /// <summary>
        /// Creates a message payload for the Input1OpMode register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public InputOpModeConfig GetPayload()
        {
            return Input1OpMode;
        }

        /// <summary>
        /// Creates a message that configures the operation mode for digital input 1.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Input1OpMode register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Input1OpMode.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that configures the operation mode for digital input 1.
    /// </summary>
    [DisplayName("TimestampedInput1OpModePayload")]
    [Description("Creates a timestamped message payload that configures the operation mode for digital input 1.")]
    public partial class CreateTimestampedInput1OpModePayload : CreateInput1OpModePayload
    {
        /// <summary>
        /// Creates a timestamped message that configures the operation mode for digital input 1.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Input1OpMode register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Input1OpMode.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that configures the operation mode for digital input 2.
    /// </summary>
    [DisplayName("Input2OpModePayload")]
    [Description("Creates a message payload that configures the operation mode for digital input 2.")]
    public partial class CreateInput2OpModePayload
    {
        /// <summary>
        /// Gets or sets the value that configures the operation mode for digital input 2.
        /// </summary>
        [Description("The value that configures the operation mode for digital input 2.")]
        public InputOpModeConfig Input2OpMode { get; set; }

        /// <summary>
        /// Creates a message payload for the Input2OpMode register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public InputOpModeConfig GetPayload()
        {
            return Input2OpMode;
        }

        /// <summary>
        /// Creates a message that configures the operation mode for digital input 2.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Input2OpMode register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Input2OpMode.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that configures the operation mode for digital input 2.
    /// </summary>
    [DisplayName("TimestampedInput2OpModePayload")]
    [Description("Creates a timestamped message payload that configures the operation mode for digital input 2.")]
    public partial class CreateTimestampedInput2OpModePayload : CreateInput2OpModePayload
    {
        /// <summary>
        /// Creates a timestamped message that configures the operation mode for digital input 2.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Input2OpMode register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Input2OpMode.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that configures the operation mode for digital input 3.
    /// </summary>
    [DisplayName("Input3OpModePayload")]
    [Description("Creates a message payload that configures the operation mode for digital input 3.")]
    public partial class CreateInput3OpModePayload
    {
        /// <summary>
        /// Gets or sets the value that configures the operation mode for digital input 3.
        /// </summary>
        [Description("The value that configures the operation mode for digital input 3.")]
        public InputOpModeConfig Input3OpMode { get; set; }

        /// <summary>
        /// Creates a message payload for the Input3OpMode register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public InputOpModeConfig GetPayload()
        {
            return Input3OpMode;
        }

        /// <summary>
        /// Creates a message that configures the operation mode for digital input 3.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Input3OpMode register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Input3OpMode.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that configures the operation mode for digital input 3.
    /// </summary>
    [DisplayName("TimestampedInput3OpModePayload")]
    [Description("Creates a timestamped message payload that configures the operation mode for digital input 3.")]
    public partial class CreateTimestampedInput3OpModePayload : CreateInput3OpModePayload
    {
        /// <summary>
        /// Creates a timestamped message that configures the operation mode for digital input 3.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Input3OpMode register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Input3OpMode.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that configures the external interlock connector state required for the device to be enabled.
    /// </summary>
    [DisplayName("InterlockEnabledPayload")]
    [Description("Creates a message payload that configures the external interlock connector state required for the device to be enabled.")]
    public partial class CreateInterlockEnabledPayload
    {
        /// <summary>
        /// Gets or sets the value that configures the external interlock connector state required for the device to be enabled.
        /// </summary>
        [Description("The value that configures the external interlock connector state required for the device to be enabled.")]
        public InterlockEnabledConfig InterlockEnabled { get; set; }

        /// <summary>
        /// Creates a message payload for the InterlockEnabled register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public InterlockEnabledConfig GetPayload()
        {
            return InterlockEnabled;
        }

        /// <summary>
        /// Creates a message that configures the external interlock connector state required for the device to be enabled.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the InterlockEnabled register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.InterlockEnabled.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that configures the external interlock connector state required for the device to be enabled.
    /// </summary>
    [DisplayName("TimestampedInterlockEnabledPayload")]
    [Description("Creates a timestamped message payload that configures the external interlock connector state required for the device to be enabled.")]
    public partial class CreateTimestampedInterlockEnabledPayload : CreateInterlockEnabledPayload
    {
        /// <summary>
        /// Creates a timestamped message that configures the external interlock connector state required for the device to be enabled.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the InterlockEnabled register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.InterlockEnabled.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that configures the dispatch rate of the accumulated steps event.
    /// </summary>
    [DisplayName("AccumulatedStepsSamplingRatePayload")]
    [Description("Creates a message payload that configures the dispatch rate of the accumulated steps event.")]
    public partial class CreateAccumulatedStepsSamplingRatePayload
    {
        /// <summary>
        /// Gets or sets the value that configures the dispatch rate of the accumulated steps event.
        /// </summary>
        [Description("The value that configures the dispatch rate of the accumulated steps event.")]
        public AccumulatedStepsSamplingRateConfig AccumulatedStepsSamplingRate { get; set; }

        /// <summary>
        /// Creates a message payload for the AccumulatedStepsSamplingRate register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public AccumulatedStepsSamplingRateConfig GetPayload()
        {
            return AccumulatedStepsSamplingRate;
        }

        /// <summary>
        /// Creates a message that configures the dispatch rate of the accumulated steps event.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the AccumulatedStepsSamplingRate register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.AccumulatedStepsSamplingRate.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that configures the dispatch rate of the accumulated steps event.
    /// </summary>
    [DisplayName("TimestampedAccumulatedStepsSamplingRatePayload")]
    [Description("Creates a timestamped message payload that configures the dispatch rate of the accumulated steps event.")]
    public partial class CreateTimestampedAccumulatedStepsSamplingRatePayload : CreateAccumulatedStepsSamplingRatePayload
    {
        /// <summary>
        /// Creates a timestamped message that configures the dispatch rate of the accumulated steps event.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the AccumulatedStepsSamplingRate register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.AccumulatedStepsSamplingRate.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that emitted when any of the motors stops.
    /// </summary>
    [DisplayName("MotorStoppedPayload")]
    [Description("Creates a message payload that emitted when any of the motors stops.")]
    public partial class CreateMotorStoppedPayload
    {
        /// <summary>
        /// Gets or sets a value that specifies which motors are currently stopped.
        /// </summary>
        [Description("Specifies which motors are currently stopped.")]
        public StepperMotors State { get; set; }

        /// <summary>
        /// Gets or sets a value that specifies which motor just stopped.
        /// </summary>
        [Description("Specifies which motor just stopped.")]
        public StepperMotors Changed { get; set; }

        /// <summary>
        /// Creates a message payload for the MotorStopped register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public MotorStoppedPayload GetPayload()
        {
            MotorStoppedPayload value;
            value.State = State;
            value.Changed = Changed;
            return value;
        }

        /// <summary>
        /// Creates a message that emitted when any of the motors stops.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the MotorStopped register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.MotorStopped.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that emitted when any of the motors stops.
    /// </summary>
    [DisplayName("TimestampedMotorStoppedPayload")]
    [Description("Creates a timestamped message payload that emitted when any of the motors stops.")]
    public partial class CreateTimestampedMotorStoppedPayload : CreateMotorStoppedPayload
    {
        /// <summary>
        /// Creates a timestamped message that emitted when any of the motors stops.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the MotorStopped register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.MotorStopped.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that contains a bit mask specifying the motor where the over voltage detection and protection mechanism occurred, which can happen when the there's a quick deceleration from a high velocity or when the motor stalls (not implemented).
    /// </summary>
    [DisplayName("MotorOverVoltageDetectionPayload")]
    [Description("Creates a message payload that contains a bit mask specifying the motor where the over voltage detection and protection mechanism occurred, which can happen when the there's a quick deceleration from a high velocity or when the motor stalls (not implemented).")]
    public partial class CreateMotorOverVoltageDetectionPayload
    {
        /// <summary>
        /// Gets or sets the value that contains a bit mask specifying the motor where the over voltage detection and protection mechanism occurred, which can happen when the there's a quick deceleration from a high velocity or when the motor stalls (not implemented).
        /// </summary>
        [Description("The value that contains a bit mask specifying the motor where the over voltage detection and protection mechanism occurred, which can happen when the there's a quick deceleration from a high velocity or when the motor stalls (not implemented).")]
        public StepperMotors MotorOverVoltageDetection { get; set; }

        /// <summary>
        /// Creates a message payload for the MotorOverVoltageDetection register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public StepperMotors GetPayload()
        {
            return MotorOverVoltageDetection;
        }

        /// <summary>
        /// Creates a message that contains a bit mask specifying the motor where the over voltage detection and protection mechanism occurred, which can happen when the there's a quick deceleration from a high velocity or when the motor stalls (not implemented).
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the MotorOverVoltageDetection register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.MotorOverVoltageDetection.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that contains a bit mask specifying the motor where the over voltage detection and protection mechanism occurred, which can happen when the there's a quick deceleration from a high velocity or when the motor stalls (not implemented).
    /// </summary>
    [DisplayName("TimestampedMotorOverVoltageDetectionPayload")]
    [Description("Creates a timestamped message payload that contains a bit mask specifying the motor where the over voltage detection and protection mechanism occurred, which can happen when the there's a quick deceleration from a high velocity or when the motor stalls (not implemented).")]
    public partial class CreateTimestampedMotorOverVoltageDetectionPayload : CreateMotorOverVoltageDetectionPayload
    {
        /// <summary>
        /// Creates a timestamped message that contains a bit mask specifying the motor where the over voltage detection and protection mechanism occurred, which can happen when the there's a quick deceleration from a high velocity or when the motor stalls (not implemented).
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the MotorOverVoltageDetection register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.MotorOverVoltageDetection.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that contains a bit mask specifying the motor that triggered the error which can be happen in case of short-circuit or driver temperature above 165 degrees celsius.
    /// </summary>
    [DisplayName("MotorRaisedErrorPayload")]
    [Description("Creates a message payload that contains a bit mask specifying the motor that triggered the error which can be happen in case of short-circuit or driver temperature above 165 degrees celsius.")]
    public partial class CreateMotorRaisedErrorPayload
    {
        /// <summary>
        /// Gets or sets the value that contains a bit mask specifying the motor that triggered the error which can be happen in case of short-circuit or driver temperature above 165 degrees celsius.
        /// </summary>
        [Description("The value that contains a bit mask specifying the motor that triggered the error which can be happen in case of short-circuit or driver temperature above 165 degrees celsius.")]
        public StepperMotors MotorRaisedError { get; set; }

        /// <summary>
        /// Creates a message payload for the MotorRaisedError register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public StepperMotors GetPayload()
        {
            return MotorRaisedError;
        }

        /// <summary>
        /// Creates a message that contains a bit mask specifying the motor that triggered the error which can be happen in case of short-circuit or driver temperature above 165 degrees celsius.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the MotorRaisedError register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.MotorRaisedError.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that contains a bit mask specifying the motor that triggered the error which can be happen in case of short-circuit or driver temperature above 165 degrees celsius.
    /// </summary>
    [DisplayName("TimestampedMotorRaisedErrorPayload")]
    [Description("Creates a timestamped message payload that contains a bit mask specifying the motor that triggered the error which can be happen in case of short-circuit or driver temperature above 165 degrees celsius.")]
    public partial class CreateTimestampedMotorRaisedErrorPayload : CreateMotorRaisedErrorPayload
    {
        /// <summary>
        /// Creates a timestamped message that contains a bit mask specifying the motor that triggered the error which can be happen in case of short-circuit or driver temperature above 165 degrees celsius.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the MotorRaisedError register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.MotorRaisedError.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that contains the quadrature encoder readings.
    /// </summary>
    [DisplayName("EncodersPayload")]
    [Description("Creates a message payload that contains the quadrature encoder readings.")]
    public partial class CreateEncodersPayload
    {
        /// <summary>
        /// Gets or sets a value that the quadrature counter on port ENC 0.
        /// </summary>
        [Description("The quadrature counter on port ENC 0.")]
        public short Encoder0 { get; set; }

        /// <summary>
        /// Gets or sets a value that the quadrature counter on port ENC 1.
        /// </summary>
        [Description("The quadrature counter on port ENC 1.")]
        public short Encoder1 { get; set; }

        /// <summary>
        /// Gets or sets a value that the quadrature counter on port ENC 2.
        /// </summary>
        [Description("The quadrature counter on port ENC 2.")]
        public short Encoder2 { get; set; }

        /// <summary>
        /// Creates a message payload for the Encoders register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public EncodersPayload GetPayload()
        {
            EncodersPayload value;
            value.Encoder0 = Encoder0;
            value.Encoder1 = Encoder1;
            value.Encoder2 = Encoder2;
            return value;
        }

        /// <summary>
        /// Creates a message that contains the quadrature encoder readings.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Encoders register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Encoders.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that contains the quadrature encoder readings.
    /// </summary>
    [DisplayName("TimestampedEncodersPayload")]
    [Description("Creates a timestamped message payload that contains the quadrature encoder readings.")]
    public partial class CreateTimestampedEncodersPayload : CreateEncodersPayload
    {
        /// <summary>
        /// Creates a timestamped message that contains the quadrature encoder readings.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Encoders register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Encoders.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that reflects the state of the digital input lines.
    /// </summary>
    [DisplayName("DigitalInputStatePayload")]
    [Description("Creates a message payload that reflects the state of the digital input lines.")]
    public partial class CreateDigitalInputStatePayload
    {
        /// <summary>
        /// Gets or sets the value that reflects the state of the digital input lines.
        /// </summary>
        [Description("The value that reflects the state of the digital input lines.")]
        public DigitalInputStates DigitalInputState { get; set; }

        /// <summary>
        /// Creates a message payload for the DigitalInputState register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public DigitalInputStates GetPayload()
        {
            return DigitalInputState;
        }

        /// <summary>
        /// Creates a message that reflects the state of the digital input lines.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the DigitalInputState register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.DigitalInputState.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that reflects the state of the digital input lines.
    /// </summary>
    [DisplayName("TimestampedDigitalInputStatePayload")]
    [Description("Creates a timestamped message payload that reflects the state of the digital input lines.")]
    public partial class CreateTimestampedDigitalInputStatePayload : CreateDigitalInputStatePayload
    {
        /// <summary>
        /// Creates a timestamped message that reflects the state of the digital input lines.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the DigitalInputState register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.DigitalInputState.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that contains the state of the device.
    /// </summary>
    [DisplayName("DeviceStatePayload")]
    [Description("Creates a message payload that contains the state of the device.")]
    public partial class CreateDeviceStatePayload
    {
        /// <summary>
        /// Gets or sets the value that contains the state of the device.
        /// </summary>
        [Description("The value that contains the state of the device.")]
        public DeviceStateMode DeviceState { get; set; }

        /// <summary>
        /// Creates a message payload for the DeviceState register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public DeviceStateMode GetPayload()
        {
            return DeviceState;
        }

        /// <summary>
        /// Creates a message that contains the state of the device.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the DeviceState register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.DeviceState.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that contains the state of the device.
    /// </summary>
    [DisplayName("TimestampedDeviceStatePayload")]
    [Description("Creates a timestamped message payload that contains the state of the device.")]
    public partial class CreateTimestampedDeviceStatePayload : CreateDeviceStatePayload
    {
        /// <summary>
        /// Creates a timestamped message that contains the state of the device.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the DeviceState register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.DeviceState.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that moves all motors by the number of steps written in this array register and set the direction according to the value's signal. If a motor is disable, the user should set the value to 0.
    /// </summary>
    [DisplayName("MoveRelativePayload")]
    [Description("Creates a message payload that moves all motors by the number of steps written in this array register and set the direction according to the value's signal. If a motor is disable, the user should set the value to 0.")]
    public partial class CreateMoveRelativePayload
    {
        /// <summary>
        /// Gets or sets a value that contains the number of steps used to move motor 0.
        /// </summary>
        [Description("Contains the number of steps used to move motor 0.")]
        public int Motor0 { get; set; }

        /// <summary>
        /// Gets or sets a value that contains the number of steps used to move motor 1.
        /// </summary>
        [Description("Contains the number of steps used to move motor 1.")]
        public int Motor1 { get; set; }

        /// <summary>
        /// Gets or sets a value that contains the number of steps used to move motor 2.
        /// </summary>
        [Description("Contains the number of steps used to move motor 2.")]
        public int Motor2 { get; set; }

        /// <summary>
        /// Gets or sets a value that contains the number of steps used to move motor 3.
        /// </summary>
        [Description("Contains the number of steps used to move motor 3.")]
        public int Motor3 { get; set; }

        /// <summary>
        /// Creates a message payload for the MoveRelative register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public MoveRelativePayload GetPayload()
        {
            MoveRelativePayload value;
            value.Motor0 = Motor0;
            value.Motor1 = Motor1;
            value.Motor2 = Motor2;
            value.Motor3 = Motor3;
            return value;
        }

        /// <summary>
        /// Creates a message that moves all motors by the number of steps written in this array register and set the direction according to the value's signal. If a motor is disable, the user should set the value to 0.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the MoveRelative register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.MoveRelative.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that moves all motors by the number of steps written in this array register and set the direction according to the value's signal. If a motor is disable, the user should set the value to 0.
    /// </summary>
    [DisplayName("TimestampedMoveRelativePayload")]
    [Description("Creates a timestamped message payload that moves all motors by the number of steps written in this array register and set the direction according to the value's signal. If a motor is disable, the user should set the value to 0.")]
    public partial class CreateTimestampedMoveRelativePayload : CreateMoveRelativePayload
    {
        /// <summary>
        /// Creates a timestamped message that moves all motors by the number of steps written in this array register and set the direction according to the value's signal. If a motor is disable, the user should set the value to 0.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the MoveRelative register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.MoveRelative.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that moves motor 0 by the number of steps written in this register and set the direction according to the value's signal.
    /// </summary>
    [DisplayName("Motor0MoveRelativePayload")]
    [Description("Creates a message payload that moves motor 0 by the number of steps written in this register and set the direction according to the value's signal.")]
    public partial class CreateMotor0MoveRelativePayload
    {
        /// <summary>
        /// Gets or sets the value that moves motor 0 by the number of steps written in this register and set the direction according to the value's signal.
        /// </summary>
        [Description("The value that moves motor 0 by the number of steps written in this register and set the direction according to the value's signal.")]
        public int Motor0MoveRelative { get; set; }

        /// <summary>
        /// Creates a message payload for the Motor0MoveRelative register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public int GetPayload()
        {
            return Motor0MoveRelative;
        }

        /// <summary>
        /// Creates a message that moves motor 0 by the number of steps written in this register and set the direction according to the value's signal.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor0MoveRelative register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor0MoveRelative.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that moves motor 0 by the number of steps written in this register and set the direction according to the value's signal.
    /// </summary>
    [DisplayName("TimestampedMotor0MoveRelativePayload")]
    [Description("Creates a timestamped message payload that moves motor 0 by the number of steps written in this register and set the direction according to the value's signal.")]
    public partial class CreateTimestampedMotor0MoveRelativePayload : CreateMotor0MoveRelativePayload
    {
        /// <summary>
        /// Creates a timestamped message that moves motor 0 by the number of steps written in this register and set the direction according to the value's signal.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor0MoveRelative register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor0MoveRelative.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that moves motor 1 by the number of steps written in this register and set the direction according to the value's signal.
    /// </summary>
    [DisplayName("Motor1MoveRelativePayload")]
    [Description("Creates a message payload that moves motor 1 by the number of steps written in this register and set the direction according to the value's signal.")]
    public partial class CreateMotor1MoveRelativePayload
    {
        /// <summary>
        /// Gets or sets the value that moves motor 1 by the number of steps written in this register and set the direction according to the value's signal.
        /// </summary>
        [Description("The value that moves motor 1 by the number of steps written in this register and set the direction according to the value's signal.")]
        public int Motor1MoveRelative { get; set; }

        /// <summary>
        /// Creates a message payload for the Motor1MoveRelative register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public int GetPayload()
        {
            return Motor1MoveRelative;
        }

        /// <summary>
        /// Creates a message that moves motor 1 by the number of steps written in this register and set the direction according to the value's signal.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor1MoveRelative register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor1MoveRelative.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that moves motor 1 by the number of steps written in this register and set the direction according to the value's signal.
    /// </summary>
    [DisplayName("TimestampedMotor1MoveRelativePayload")]
    [Description("Creates a timestamped message payload that moves motor 1 by the number of steps written in this register and set the direction according to the value's signal.")]
    public partial class CreateTimestampedMotor1MoveRelativePayload : CreateMotor1MoveRelativePayload
    {
        /// <summary>
        /// Creates a timestamped message that moves motor 1 by the number of steps written in this register and set the direction according to the value's signal.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor1MoveRelative register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor1MoveRelative.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that moves motor 2 by the number of steps written in this register and set the direction according to the value's signal.
    /// </summary>
    [DisplayName("Motor2MoveRelativePayload")]
    [Description("Creates a message payload that moves motor 2 by the number of steps written in this register and set the direction according to the value's signal.")]
    public partial class CreateMotor2MoveRelativePayload
    {
        /// <summary>
        /// Gets or sets the value that moves motor 2 by the number of steps written in this register and set the direction according to the value's signal.
        /// </summary>
        [Description("The value that moves motor 2 by the number of steps written in this register and set the direction according to the value's signal.")]
        public int Motor2MoveRelative { get; set; }

        /// <summary>
        /// Creates a message payload for the Motor2MoveRelative register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public int GetPayload()
        {
            return Motor2MoveRelative;
        }

        /// <summary>
        /// Creates a message that moves motor 2 by the number of steps written in this register and set the direction according to the value's signal.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor2MoveRelative register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor2MoveRelative.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that moves motor 2 by the number of steps written in this register and set the direction according to the value's signal.
    /// </summary>
    [DisplayName("TimestampedMotor2MoveRelativePayload")]
    [Description("Creates a timestamped message payload that moves motor 2 by the number of steps written in this register and set the direction according to the value's signal.")]
    public partial class CreateTimestampedMotor2MoveRelativePayload : CreateMotor2MoveRelativePayload
    {
        /// <summary>
        /// Creates a timestamped message that moves motor 2 by the number of steps written in this register and set the direction according to the value's signal.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor2MoveRelative register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor2MoveRelative.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that moves motor 3 by the number of steps written in this register and set the direction according to the value's signal.
    /// </summary>
    [DisplayName("Motor3MoveRelativePayload")]
    [Description("Creates a message payload that moves motor 3 by the number of steps written in this register and set the direction according to the value's signal.")]
    public partial class CreateMotor3MoveRelativePayload
    {
        /// <summary>
        /// Gets or sets the value that moves motor 3 by the number of steps written in this register and set the direction according to the value's signal.
        /// </summary>
        [Description("The value that moves motor 3 by the number of steps written in this register and set the direction according to the value's signal.")]
        public int Motor3MoveRelative { get; set; }

        /// <summary>
        /// Creates a message payload for the Motor3MoveRelative register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public int GetPayload()
        {
            return Motor3MoveRelative;
        }

        /// <summary>
        /// Creates a message that moves motor 3 by the number of steps written in this register and set the direction according to the value's signal.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor3MoveRelative register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor3MoveRelative.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that moves motor 3 by the number of steps written in this register and set the direction according to the value's signal.
    /// </summary>
    [DisplayName("TimestampedMotor3MoveRelativePayload")]
    [Description("Creates a timestamped message payload that moves motor 3 by the number of steps written in this register and set the direction according to the value's signal.")]
    public partial class CreateTimestampedMotor3MoveRelativePayload : CreateMotor3MoveRelativePayload
    {
        /// <summary>
        /// Creates a timestamped message that moves motor 3 by the number of steps written in this register and set the direction according to the value's signal.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor3MoveRelative register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor3MoveRelative.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that moves all motors to the absolute position written in this array register. If a motor is disable, the user should set the value to 0.
    /// </summary>
    [DisplayName("MoveAbsolutePayload")]
    [Description("Creates a message payload that moves all motors to the absolute position written in this array register. If a motor is disable, the user should set the value to 0.")]
    public partial class CreateMoveAbsolutePayload
    {
        /// <summary>
        /// Gets or sets a value that contains the absolute position to move motor 0.
        /// </summary>
        [Description("Contains the absolute position to move motor 0.")]
        public int Motor0 { get; set; }

        /// <summary>
        /// Gets or sets a value that contains the absolute position to move motor 1.
        /// </summary>
        [Description("Contains the absolute position to move motor 1.")]
        public int Motor1 { get; set; }

        /// <summary>
        /// Gets or sets a value that contains the absolute position to move motor 2.
        /// </summary>
        [Description("Contains the absolute position to move motor 2.")]
        public int Motor2 { get; set; }

        /// <summary>
        /// Gets or sets a value that contains the absolute position to move motor 3.
        /// </summary>
        [Description("Contains the absolute position to move motor 3.")]
        public int Motor3 { get; set; }

        /// <summary>
        /// Creates a message payload for the MoveAbsolute register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public MoveAbsolutePayload GetPayload()
        {
            MoveAbsolutePayload value;
            value.Motor0 = Motor0;
            value.Motor1 = Motor1;
            value.Motor2 = Motor2;
            value.Motor3 = Motor3;
            return value;
        }

        /// <summary>
        /// Creates a message that moves all motors to the absolute position written in this array register. If a motor is disable, the user should set the value to 0.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the MoveAbsolute register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.MoveAbsolute.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that moves all motors to the absolute position written in this array register. If a motor is disable, the user should set the value to 0.
    /// </summary>
    [DisplayName("TimestampedMoveAbsolutePayload")]
    [Description("Creates a timestamped message payload that moves all motors to the absolute position written in this array register. If a motor is disable, the user should set the value to 0.")]
    public partial class CreateTimestampedMoveAbsolutePayload : CreateMoveAbsolutePayload
    {
        /// <summary>
        /// Creates a timestamped message that moves all motors to the absolute position written in this array register. If a motor is disable, the user should set the value to 0.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the MoveAbsolute register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.MoveAbsolute.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that moves motor 0 to the absolute position written in this register.
    /// </summary>
    [DisplayName("Motor0MoveAbsolutePayload")]
    [Description("Creates a message payload that moves motor 0 to the absolute position written in this register.")]
    public partial class CreateMotor0MoveAbsolutePayload
    {
        /// <summary>
        /// Gets or sets the value that moves motor 0 to the absolute position written in this register.
        /// </summary>
        [Description("The value that moves motor 0 to the absolute position written in this register.")]
        public int Motor0MoveAbsolute { get; set; }

        /// <summary>
        /// Creates a message payload for the Motor0MoveAbsolute register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public int GetPayload()
        {
            return Motor0MoveAbsolute;
        }

        /// <summary>
        /// Creates a message that moves motor 0 to the absolute position written in this register.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor0MoveAbsolute register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor0MoveAbsolute.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that moves motor 0 to the absolute position written in this register.
    /// </summary>
    [DisplayName("TimestampedMotor0MoveAbsolutePayload")]
    [Description("Creates a timestamped message payload that moves motor 0 to the absolute position written in this register.")]
    public partial class CreateTimestampedMotor0MoveAbsolutePayload : CreateMotor0MoveAbsolutePayload
    {
        /// <summary>
        /// Creates a timestamped message that moves motor 0 to the absolute position written in this register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor0MoveAbsolute register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor0MoveAbsolute.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that moves motor 1 to the absolute position written in this register.
    /// </summary>
    [DisplayName("Motor1MoveAbsolutePayload")]
    [Description("Creates a message payload that moves motor 1 to the absolute position written in this register.")]
    public partial class CreateMotor1MoveAbsolutePayload
    {
        /// <summary>
        /// Gets or sets the value that moves motor 1 to the absolute position written in this register.
        /// </summary>
        [Description("The value that moves motor 1 to the absolute position written in this register.")]
        public int Motor1MoveAbsolute { get; set; }

        /// <summary>
        /// Creates a message payload for the Motor1MoveAbsolute register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public int GetPayload()
        {
            return Motor1MoveAbsolute;
        }

        /// <summary>
        /// Creates a message that moves motor 1 to the absolute position written in this register.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor1MoveAbsolute register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor1MoveAbsolute.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that moves motor 1 to the absolute position written in this register.
    /// </summary>
    [DisplayName("TimestampedMotor1MoveAbsolutePayload")]
    [Description("Creates a timestamped message payload that moves motor 1 to the absolute position written in this register.")]
    public partial class CreateTimestampedMotor1MoveAbsolutePayload : CreateMotor1MoveAbsolutePayload
    {
        /// <summary>
        /// Creates a timestamped message that moves motor 1 to the absolute position written in this register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor1MoveAbsolute register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor1MoveAbsolute.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that moves motor 2 to the absolute position written in this register.
    /// </summary>
    [DisplayName("Motor2MoveAbsolutePayload")]
    [Description("Creates a message payload that moves motor 2 to the absolute position written in this register.")]
    public partial class CreateMotor2MoveAbsolutePayload
    {
        /// <summary>
        /// Gets or sets the value that moves motor 2 to the absolute position written in this register.
        /// </summary>
        [Description("The value that moves motor 2 to the absolute position written in this register.")]
        public int Motor2MoveAbsolute { get; set; }

        /// <summary>
        /// Creates a message payload for the Motor2MoveAbsolute register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public int GetPayload()
        {
            return Motor2MoveAbsolute;
        }

        /// <summary>
        /// Creates a message that moves motor 2 to the absolute position written in this register.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor2MoveAbsolute register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor2MoveAbsolute.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that moves motor 2 to the absolute position written in this register.
    /// </summary>
    [DisplayName("TimestampedMotor2MoveAbsolutePayload")]
    [Description("Creates a timestamped message payload that moves motor 2 to the absolute position written in this register.")]
    public partial class CreateTimestampedMotor2MoveAbsolutePayload : CreateMotor2MoveAbsolutePayload
    {
        /// <summary>
        /// Creates a timestamped message that moves motor 2 to the absolute position written in this register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor2MoveAbsolute register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor2MoveAbsolute.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that moves motor 3 to the absolute position written in this register.
    /// </summary>
    [DisplayName("Motor3MoveAbsolutePayload")]
    [Description("Creates a message payload that moves motor 3 to the absolute position written in this register.")]
    public partial class CreateMotor3MoveAbsolutePayload
    {
        /// <summary>
        /// Gets or sets the value that moves motor 3 to the absolute position written in this register.
        /// </summary>
        [Description("The value that moves motor 3 to the absolute position written in this register.")]
        public int Motor3MoveAbsolute { get; set; }

        /// <summary>
        /// Creates a message payload for the Motor3MoveAbsolute register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public int GetPayload()
        {
            return Motor3MoveAbsolute;
        }

        /// <summary>
        /// Creates a message that moves motor 3 to the absolute position written in this register.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor3MoveAbsolute register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor3MoveAbsolute.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that moves motor 3 to the absolute position written in this register.
    /// </summary>
    [DisplayName("TimestampedMotor3MoveAbsolutePayload")]
    [Description("Creates a timestamped message payload that moves motor 3 to the absolute position written in this register.")]
    public partial class CreateTimestampedMotor3MoveAbsolutePayload : CreateMotor3MoveAbsolutePayload
    {
        /// <summary>
        /// Creates a timestamped message that moves motor 3 to the absolute position written in this register.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor3MoveAbsolute register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor3MoveAbsolute.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that contains the accumulated steps of all motors. Write a value to set the accumulated steps. An event will be emitted with a dispatch rate defined in AccumulatedStepsSamplingRate.
    /// </summary>
    [DisplayName("AccumulatedStepsPayload")]
    [Description("Creates a message payload that contains the accumulated steps of all motors. Write a value to set the accumulated steps. An event will be emitted with a dispatch rate defined in AccumulatedStepsSamplingRate.")]
    public partial class CreateAccumulatedStepsPayload
    {
        /// <summary>
        /// Gets or sets a value that contains the accumulated steps of motor 0.
        /// </summary>
        [Description("Contains the accumulated steps of motor 0.")]
        public int Motor0 { get; set; }

        /// <summary>
        /// Gets or sets a value that contains the accumulated steps of motor 1.
        /// </summary>
        [Description("Contains the accumulated steps of motor 1.")]
        public int Motor1 { get; set; }

        /// <summary>
        /// Gets or sets a value that contains the accumulated steps of motor 2.
        /// </summary>
        [Description("Contains the accumulated steps of motor 2.")]
        public int Motor2 { get; set; }

        /// <summary>
        /// Gets or sets a value that contains the accumulated steps of motor 3.
        /// </summary>
        [Description("Contains the accumulated steps of motor 3.")]
        public int Motor3 { get; set; }

        /// <summary>
        /// Creates a message payload for the AccumulatedSteps register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public AccumulatedStepsPayload GetPayload()
        {
            AccumulatedStepsPayload value;
            value.Motor0 = Motor0;
            value.Motor1 = Motor1;
            value.Motor2 = Motor2;
            value.Motor3 = Motor3;
            return value;
        }

        /// <summary>
        /// Creates a message that contains the accumulated steps of all motors. Write a value to set the accumulated steps. An event will be emitted with a dispatch rate defined in AccumulatedStepsSamplingRate.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the AccumulatedSteps register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.AccumulatedSteps.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that contains the accumulated steps of all motors. Write a value to set the accumulated steps. An event will be emitted with a dispatch rate defined in AccumulatedStepsSamplingRate.
    /// </summary>
    [DisplayName("TimestampedAccumulatedStepsPayload")]
    [Description("Creates a timestamped message payload that contains the accumulated steps of all motors. Write a value to set the accumulated steps. An event will be emitted with a dispatch rate defined in AccumulatedStepsSamplingRate.")]
    public partial class CreateTimestampedAccumulatedStepsPayload : CreateAccumulatedStepsPayload
    {
        /// <summary>
        /// Creates a timestamped message that contains the accumulated steps of all motors. Write a value to set the accumulated steps. An event will be emitted with a dispatch rate defined in AccumulatedStepsSamplingRate.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the AccumulatedSteps register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.AccumulatedSteps.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that contains the accumulated number of steps of motor 0. Write a value to set the current number of accumulated steps.
    /// </summary>
    [DisplayName("Motor0AccumulatedStepsPayload")]
    [Description("Creates a message payload that contains the accumulated number of steps of motor 0. Write a value to set the current number of accumulated steps.")]
    public partial class CreateMotor0AccumulatedStepsPayload
    {
        /// <summary>
        /// Gets or sets the value that contains the accumulated number of steps of motor 0. Write a value to set the current number of accumulated steps.
        /// </summary>
        [Description("The value that contains the accumulated number of steps of motor 0. Write a value to set the current number of accumulated steps.")]
        public int Motor0AccumulatedSteps { get; set; }

        /// <summary>
        /// Creates a message payload for the Motor0AccumulatedSteps register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public int GetPayload()
        {
            return Motor0AccumulatedSteps;
        }

        /// <summary>
        /// Creates a message that contains the accumulated number of steps of motor 0. Write a value to set the current number of accumulated steps.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor0AccumulatedSteps register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor0AccumulatedSteps.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that contains the accumulated number of steps of motor 0. Write a value to set the current number of accumulated steps.
    /// </summary>
    [DisplayName("TimestampedMotor0AccumulatedStepsPayload")]
    [Description("Creates a timestamped message payload that contains the accumulated number of steps of motor 0. Write a value to set the current number of accumulated steps.")]
    public partial class CreateTimestampedMotor0AccumulatedStepsPayload : CreateMotor0AccumulatedStepsPayload
    {
        /// <summary>
        /// Creates a timestamped message that contains the accumulated number of steps of motor 0. Write a value to set the current number of accumulated steps.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor0AccumulatedSteps register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor0AccumulatedSteps.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that contains the accumulated number of steps of motor 1. Write a value to set the current number of accumulated steps.
    /// </summary>
    [DisplayName("Motor1AccumulatedStepsPayload")]
    [Description("Creates a message payload that contains the accumulated number of steps of motor 1. Write a value to set the current number of accumulated steps.")]
    public partial class CreateMotor1AccumulatedStepsPayload
    {
        /// <summary>
        /// Gets or sets the value that contains the accumulated number of steps of motor 1. Write a value to set the current number of accumulated steps.
        /// </summary>
        [Description("The value that contains the accumulated number of steps of motor 1. Write a value to set the current number of accumulated steps.")]
        public int Motor1AccumulatedSteps { get; set; }

        /// <summary>
        /// Creates a message payload for the Motor1AccumulatedSteps register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public int GetPayload()
        {
            return Motor1AccumulatedSteps;
        }

        /// <summary>
        /// Creates a message that contains the accumulated number of steps of motor 1. Write a value to set the current number of accumulated steps.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor1AccumulatedSteps register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor1AccumulatedSteps.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that contains the accumulated number of steps of motor 1. Write a value to set the current number of accumulated steps.
    /// </summary>
    [DisplayName("TimestampedMotor1AccumulatedStepsPayload")]
    [Description("Creates a timestamped message payload that contains the accumulated number of steps of motor 1. Write a value to set the current number of accumulated steps.")]
    public partial class CreateTimestampedMotor1AccumulatedStepsPayload : CreateMotor1AccumulatedStepsPayload
    {
        /// <summary>
        /// Creates a timestamped message that contains the accumulated number of steps of motor 1. Write a value to set the current number of accumulated steps.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor1AccumulatedSteps register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor1AccumulatedSteps.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that contains the accumulated number of steps of motor 2. Write a value to set the current number of accumulated steps.
    /// </summary>
    [DisplayName("Motor2AccumulatedStepsPayload")]
    [Description("Creates a message payload that contains the accumulated number of steps of motor 2. Write a value to set the current number of accumulated steps.")]
    public partial class CreateMotor2AccumulatedStepsPayload
    {
        /// <summary>
        /// Gets or sets the value that contains the accumulated number of steps of motor 2. Write a value to set the current number of accumulated steps.
        /// </summary>
        [Description("The value that contains the accumulated number of steps of motor 2. Write a value to set the current number of accumulated steps.")]
        public int Motor2AccumulatedSteps { get; set; }

        /// <summary>
        /// Creates a message payload for the Motor2AccumulatedSteps register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public int GetPayload()
        {
            return Motor2AccumulatedSteps;
        }

        /// <summary>
        /// Creates a message that contains the accumulated number of steps of motor 2. Write a value to set the current number of accumulated steps.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor2AccumulatedSteps register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor2AccumulatedSteps.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that contains the accumulated number of steps of motor 2. Write a value to set the current number of accumulated steps.
    /// </summary>
    [DisplayName("TimestampedMotor2AccumulatedStepsPayload")]
    [Description("Creates a timestamped message payload that contains the accumulated number of steps of motor 2. Write a value to set the current number of accumulated steps.")]
    public partial class CreateTimestampedMotor2AccumulatedStepsPayload : CreateMotor2AccumulatedStepsPayload
    {
        /// <summary>
        /// Creates a timestamped message that contains the accumulated number of steps of motor 2. Write a value to set the current number of accumulated steps.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor2AccumulatedSteps register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor2AccumulatedSteps.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that contains the accumulated number of steps of motor 3. Write a value to set the current number of accumulated steps.
    /// </summary>
    [DisplayName("Motor3AccumulatedStepsPayload")]
    [Description("Creates a message payload that contains the accumulated number of steps of motor 3. Write a value to set the current number of accumulated steps.")]
    public partial class CreateMotor3AccumulatedStepsPayload
    {
        /// <summary>
        /// Gets or sets the value that contains the accumulated number of steps of motor 3. Write a value to set the current number of accumulated steps.
        /// </summary>
        [Description("The value that contains the accumulated number of steps of motor 3. Write a value to set the current number of accumulated steps.")]
        public int Motor3AccumulatedSteps { get; set; }

        /// <summary>
        /// Creates a message payload for the Motor3AccumulatedSteps register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public int GetPayload()
        {
            return Motor3AccumulatedSteps;
        }

        /// <summary>
        /// Creates a message that contains the accumulated number of steps of motor 3. Write a value to set the current number of accumulated steps.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor3AccumulatedSteps register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor3AccumulatedSteps.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that contains the accumulated number of steps of motor 3. Write a value to set the current number of accumulated steps.
    /// </summary>
    [DisplayName("TimestampedMotor3AccumulatedStepsPayload")]
    [Description("Creates a timestamped message payload that contains the accumulated number of steps of motor 3. Write a value to set the current number of accumulated steps.")]
    public partial class CreateTimestampedMotor3AccumulatedStepsPayload : CreateMotor3AccumulatedStepsPayload
    {
        /// <summary>
        /// Creates a timestamped message that contains the accumulated number of steps of motor 3. Write a value to set the current number of accumulated steps.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor3AccumulatedSteps register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor3AccumulatedSteps.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that defines the limit of the accumulated steps for the positive movement of all motors. The device will not let the motors move further than this value. A value equal to 0 will disable the limits.
    /// </summary>
    [DisplayName("MaxPositionPayload")]
    [Description("Creates a message payload that defines the limit of the accumulated steps for the positive movement of all motors. The device will not let the motors move further than this value. A value equal to 0 will disable the limits.")]
    public partial class CreateMaxPositionPayload
    {
        /// <summary>
        /// Gets or sets a value that defines the limit of the accumulated steps for the positive movement of motor 0. The device will not let the motor move further than this value.
        /// </summary>
        [Description("Defines the limit of the accumulated steps for the positive movement of motor 0. The device will not let the motor move further than this value.")]
        public int Motor0 { get; set; }

        /// <summary>
        /// Gets or sets a value that defines the limit of the accumulated steps for the positive movement of motor 1. The device will not let the motor move further than this value.
        /// </summary>
        [Description("Defines the limit of the accumulated steps for the positive movement of motor 1. The device will not let the motor move further than this value.")]
        public int Motor1 { get; set; }

        /// <summary>
        /// Gets or sets a value that defines the limit of the accumulated steps for the positive movement of motor 2. The device will not let the motor move further than this value.
        /// </summary>
        [Description("Defines the limit of the accumulated steps for the positive movement of motor 2. The device will not let the motor move further than this value.")]
        public int Motor2 { get; set; }

        /// <summary>
        /// Gets or sets a value that defines the limit of the accumulated steps for the positive movement of motor 3. The device will not let the motor move further than this value.
        /// </summary>
        [Description("Defines the limit of the accumulated steps for the positive movement of motor 3. The device will not let the motor move further than this value.")]
        public int Motor3 { get; set; }

        /// <summary>
        /// Creates a message payload for the MaxPosition register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public MaxPositionPayload GetPayload()
        {
            MaxPositionPayload value;
            value.Motor0 = Motor0;
            value.Motor1 = Motor1;
            value.Motor2 = Motor2;
            value.Motor3 = Motor3;
            return value;
        }

        /// <summary>
        /// Creates a message that defines the limit of the accumulated steps for the positive movement of all motors. The device will not let the motors move further than this value. A value equal to 0 will disable the limits.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the MaxPosition register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.MaxPosition.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that defines the limit of the accumulated steps for the positive movement of all motors. The device will not let the motors move further than this value. A value equal to 0 will disable the limits.
    /// </summary>
    [DisplayName("TimestampedMaxPositionPayload")]
    [Description("Creates a timestamped message payload that defines the limit of the accumulated steps for the positive movement of all motors. The device will not let the motors move further than this value. A value equal to 0 will disable the limits.")]
    public partial class CreateTimestampedMaxPositionPayload : CreateMaxPositionPayload
    {
        /// <summary>
        /// Creates a timestamped message that defines the limit of the accumulated steps for the positive movement of all motors. The device will not let the motors move further than this value. A value equal to 0 will disable the limits.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the MaxPosition register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.MaxPosition.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that specifies the limit of the accumulated steps for the positive movement of motor 0. The device will not let the motor move further than this value. A value equal to 0 disables the feature.
    /// </summary>
    [DisplayName("Motor0MaxPositionPayload")]
    [Description("Creates a message payload that specifies the limit of the accumulated steps for the positive movement of motor 0. The device will not let the motor move further than this value. A value equal to 0 disables the feature.")]
    public partial class CreateMotor0MaxPositionPayload
    {
        /// <summary>
        /// Gets or sets the value that specifies the limit of the accumulated steps for the positive movement of motor 0. The device will not let the motor move further than this value. A value equal to 0 disables the feature.
        /// </summary>
        [Description("The value that specifies the limit of the accumulated steps for the positive movement of motor 0. The device will not let the motor move further than this value. A value equal to 0 disables the feature.")]
        public int Motor0MaxPosition { get; set; }

        /// <summary>
        /// Creates a message payload for the Motor0MaxPosition register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public int GetPayload()
        {
            return Motor0MaxPosition;
        }

        /// <summary>
        /// Creates a message that specifies the limit of the accumulated steps for the positive movement of motor 0. The device will not let the motor move further than this value. A value equal to 0 disables the feature.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor0MaxPosition register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor0MaxPosition.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that specifies the limit of the accumulated steps for the positive movement of motor 0. The device will not let the motor move further than this value. A value equal to 0 disables the feature.
    /// </summary>
    [DisplayName("TimestampedMotor0MaxPositionPayload")]
    [Description("Creates a timestamped message payload that specifies the limit of the accumulated steps for the positive movement of motor 0. The device will not let the motor move further than this value. A value equal to 0 disables the feature.")]
    public partial class CreateTimestampedMotor0MaxPositionPayload : CreateMotor0MaxPositionPayload
    {
        /// <summary>
        /// Creates a timestamped message that specifies the limit of the accumulated steps for the positive movement of motor 0. The device will not let the motor move further than this value. A value equal to 0 disables the feature.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor0MaxPosition register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor0MaxPosition.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that specifies the limit of the accumulated steps for the positive movement of motor 1. The device will not let the motor move further than this value. A value equal to 0 disables the feature.
    /// </summary>
    [DisplayName("Motor1MaxPositionPayload")]
    [Description("Creates a message payload that specifies the limit of the accumulated steps for the positive movement of motor 1. The device will not let the motor move further than this value. A value equal to 0 disables the feature.")]
    public partial class CreateMotor1MaxPositionPayload
    {
        /// <summary>
        /// Gets or sets the value that specifies the limit of the accumulated steps for the positive movement of motor 1. The device will not let the motor move further than this value. A value equal to 0 disables the feature.
        /// </summary>
        [Description("The value that specifies the limit of the accumulated steps for the positive movement of motor 1. The device will not let the motor move further than this value. A value equal to 0 disables the feature.")]
        public int Motor1MaxPosition { get; set; }

        /// <summary>
        /// Creates a message payload for the Motor1MaxPosition register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public int GetPayload()
        {
            return Motor1MaxPosition;
        }

        /// <summary>
        /// Creates a message that specifies the limit of the accumulated steps for the positive movement of motor 1. The device will not let the motor move further than this value. A value equal to 0 disables the feature.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor1MaxPosition register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor1MaxPosition.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that specifies the limit of the accumulated steps for the positive movement of motor 1. The device will not let the motor move further than this value. A value equal to 0 disables the feature.
    /// </summary>
    [DisplayName("TimestampedMotor1MaxPositionPayload")]
    [Description("Creates a timestamped message payload that specifies the limit of the accumulated steps for the positive movement of motor 1. The device will not let the motor move further than this value. A value equal to 0 disables the feature.")]
    public partial class CreateTimestampedMotor1MaxPositionPayload : CreateMotor1MaxPositionPayload
    {
        /// <summary>
        /// Creates a timestamped message that specifies the limit of the accumulated steps for the positive movement of motor 1. The device will not let the motor move further than this value. A value equal to 0 disables the feature.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor1MaxPosition register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor1MaxPosition.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that specifies the limit of the accumulated steps for the positive movement of motor 2. The device will not let the motor move further than this value. A value equal to 0 disables the feature.
    /// </summary>
    [DisplayName("Motor2MaxPositionPayload")]
    [Description("Creates a message payload that specifies the limit of the accumulated steps for the positive movement of motor 2. The device will not let the motor move further than this value. A value equal to 0 disables the feature.")]
    public partial class CreateMotor2MaxPositionPayload
    {
        /// <summary>
        /// Gets or sets the value that specifies the limit of the accumulated steps for the positive movement of motor 2. The device will not let the motor move further than this value. A value equal to 0 disables the feature.
        /// </summary>
        [Description("The value that specifies the limit of the accumulated steps for the positive movement of motor 2. The device will not let the motor move further than this value. A value equal to 0 disables the feature.")]
        public int Motor2MaxPosition { get; set; }

        /// <summary>
        /// Creates a message payload for the Motor2MaxPosition register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public int GetPayload()
        {
            return Motor2MaxPosition;
        }

        /// <summary>
        /// Creates a message that specifies the limit of the accumulated steps for the positive movement of motor 2. The device will not let the motor move further than this value. A value equal to 0 disables the feature.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor2MaxPosition register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor2MaxPosition.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that specifies the limit of the accumulated steps for the positive movement of motor 2. The device will not let the motor move further than this value. A value equal to 0 disables the feature.
    /// </summary>
    [DisplayName("TimestampedMotor2MaxPositionPayload")]
    [Description("Creates a timestamped message payload that specifies the limit of the accumulated steps for the positive movement of motor 2. The device will not let the motor move further than this value. A value equal to 0 disables the feature.")]
    public partial class CreateTimestampedMotor2MaxPositionPayload : CreateMotor2MaxPositionPayload
    {
        /// <summary>
        /// Creates a timestamped message that specifies the limit of the accumulated steps for the positive movement of motor 2. The device will not let the motor move further than this value. A value equal to 0 disables the feature.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor2MaxPosition register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor2MaxPosition.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that specifies the limit of the accumulated steps for the positive movement of motor 3. The device will not let the motor move further than this value. A value equal to 0 disables the feature.
    /// </summary>
    [DisplayName("Motor3MaxPositionPayload")]
    [Description("Creates a message payload that specifies the limit of the accumulated steps for the positive movement of motor 3. The device will not let the motor move further than this value. A value equal to 0 disables the feature.")]
    public partial class CreateMotor3MaxPositionPayload
    {
        /// <summary>
        /// Gets or sets the value that specifies the limit of the accumulated steps for the positive movement of motor 3. The device will not let the motor move further than this value. A value equal to 0 disables the feature.
        /// </summary>
        [Description("The value that specifies the limit of the accumulated steps for the positive movement of motor 3. The device will not let the motor move further than this value. A value equal to 0 disables the feature.")]
        public int Motor3MaxPosition { get; set; }

        /// <summary>
        /// Creates a message payload for the Motor3MaxPosition register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public int GetPayload()
        {
            return Motor3MaxPosition;
        }

        /// <summary>
        /// Creates a message that specifies the limit of the accumulated steps for the positive movement of motor 3. The device will not let the motor move further than this value. A value equal to 0 disables the feature.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor3MaxPosition register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor3MaxPosition.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that specifies the limit of the accumulated steps for the positive movement of motor 3. The device will not let the motor move further than this value. A value equal to 0 disables the feature.
    /// </summary>
    [DisplayName("TimestampedMotor3MaxPositionPayload")]
    [Description("Creates a timestamped message payload that specifies the limit of the accumulated steps for the positive movement of motor 3. The device will not let the motor move further than this value. A value equal to 0 disables the feature.")]
    public partial class CreateTimestampedMotor3MaxPositionPayload : CreateMotor3MaxPositionPayload
    {
        /// <summary>
        /// Creates a timestamped message that specifies the limit of the accumulated steps for the positive movement of motor 3. The device will not let the motor move further than this value. A value equal to 0 disables the feature.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor3MaxPosition register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor3MaxPosition.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that defines the limit of the accumulated steps for the negative movement of all motors. The device will not let the motors move further than this value. A value equal to 0 will disable the limits.
    /// </summary>
    [DisplayName("MinPositionPayload")]
    [Description("Creates a message payload that defines the limit of the accumulated steps for the negative movement of all motors. The device will not let the motors move further than this value. A value equal to 0 will disable the limits.")]
    public partial class CreateMinPositionPayload
    {
        /// <summary>
        /// Gets or sets a value that defines the limit of the accumulated steps for the negative movement of motor 0. The device will not let the motor move further than this value.
        /// </summary>
        [Description("Defines the limit of the accumulated steps for the negative movement of motor 0. The device will not let the motor move further than this value.")]
        public int Motor0 { get; set; }

        /// <summary>
        /// Gets or sets a value that defines the limit of the accumulated steps for the negative movement of motor 1. The device will not let the motor move further than this value.
        /// </summary>
        [Description("Defines the limit of the accumulated steps for the negative movement of motor 1. The device will not let the motor move further than this value.")]
        public int Motor1 { get; set; }

        /// <summary>
        /// Gets or sets a value that defines the limit of the accumulated steps for the negative movement of motor 2. The device will not let the motor move further than this value.
        /// </summary>
        [Description("Defines the limit of the accumulated steps for the negative movement of motor 2. The device will not let the motor move further than this value.")]
        public int Motor2 { get; set; }

        /// <summary>
        /// Gets or sets a value that defines the limit of the accumulated steps for the negative movement of motor 3. The device will not let the motor move further than this value.
        /// </summary>
        [Description("Defines the limit of the accumulated steps for the negative movement of motor 3. The device will not let the motor move further than this value.")]
        public int Motor3 { get; set; }

        /// <summary>
        /// Creates a message payload for the MinPosition register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public MinPositionPayload GetPayload()
        {
            MinPositionPayload value;
            value.Motor0 = Motor0;
            value.Motor1 = Motor1;
            value.Motor2 = Motor2;
            value.Motor3 = Motor3;
            return value;
        }

        /// <summary>
        /// Creates a message that defines the limit of the accumulated steps for the negative movement of all motors. The device will not let the motors move further than this value. A value equal to 0 will disable the limits.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the MinPosition register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.MinPosition.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that defines the limit of the accumulated steps for the negative movement of all motors. The device will not let the motors move further than this value. A value equal to 0 will disable the limits.
    /// </summary>
    [DisplayName("TimestampedMinPositionPayload")]
    [Description("Creates a timestamped message payload that defines the limit of the accumulated steps for the negative movement of all motors. The device will not let the motors move further than this value. A value equal to 0 will disable the limits.")]
    public partial class CreateTimestampedMinPositionPayload : CreateMinPositionPayload
    {
        /// <summary>
        /// Creates a timestamped message that defines the limit of the accumulated steps for the negative movement of all motors. The device will not let the motors move further than this value. A value equal to 0 will disable the limits.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the MinPosition register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.MinPosition.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that specifies the limit of the accumulated steps for the negative movement of motor 0. The device will not let the motor move further than this value. A value equal to 0 disables the feature.
    /// </summary>
    [DisplayName("Motor0MinPositionPayload")]
    [Description("Creates a message payload that specifies the limit of the accumulated steps for the negative movement of motor 0. The device will not let the motor move further than this value. A value equal to 0 disables the feature.")]
    public partial class CreateMotor0MinPositionPayload
    {
        /// <summary>
        /// Gets or sets the value that specifies the limit of the accumulated steps for the negative movement of motor 0. The device will not let the motor move further than this value. A value equal to 0 disables the feature.
        /// </summary>
        [Description("The value that specifies the limit of the accumulated steps for the negative movement of motor 0. The device will not let the motor move further than this value. A value equal to 0 disables the feature.")]
        public int Motor0MinPosition { get; set; }

        /// <summary>
        /// Creates a message payload for the Motor0MinPosition register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public int GetPayload()
        {
            return Motor0MinPosition;
        }

        /// <summary>
        /// Creates a message that specifies the limit of the accumulated steps for the negative movement of motor 0. The device will not let the motor move further than this value. A value equal to 0 disables the feature.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor0MinPosition register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor0MinPosition.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that specifies the limit of the accumulated steps for the negative movement of motor 0. The device will not let the motor move further than this value. A value equal to 0 disables the feature.
    /// </summary>
    [DisplayName("TimestampedMotor0MinPositionPayload")]
    [Description("Creates a timestamped message payload that specifies the limit of the accumulated steps for the negative movement of motor 0. The device will not let the motor move further than this value. A value equal to 0 disables the feature.")]
    public partial class CreateTimestampedMotor0MinPositionPayload : CreateMotor0MinPositionPayload
    {
        /// <summary>
        /// Creates a timestamped message that specifies the limit of the accumulated steps for the negative movement of motor 0. The device will not let the motor move further than this value. A value equal to 0 disables the feature.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor0MinPosition register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor0MinPosition.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that specifies the limit of the accumulated steps for the negative movement of motor 1. The device will not let the motor move further than this value. A value equal to 0 disables the feature.
    /// </summary>
    [DisplayName("Motor1MinPositionPayload")]
    [Description("Creates a message payload that specifies the limit of the accumulated steps for the negative movement of motor 1. The device will not let the motor move further than this value. A value equal to 0 disables the feature.")]
    public partial class CreateMotor1MinPositionPayload
    {
        /// <summary>
        /// Gets or sets the value that specifies the limit of the accumulated steps for the negative movement of motor 1. The device will not let the motor move further than this value. A value equal to 0 disables the feature.
        /// </summary>
        [Description("The value that specifies the limit of the accumulated steps for the negative movement of motor 1. The device will not let the motor move further than this value. A value equal to 0 disables the feature.")]
        public int Motor1MinPosition { get; set; }

        /// <summary>
        /// Creates a message payload for the Motor1MinPosition register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public int GetPayload()
        {
            return Motor1MinPosition;
        }

        /// <summary>
        /// Creates a message that specifies the limit of the accumulated steps for the negative movement of motor 1. The device will not let the motor move further than this value. A value equal to 0 disables the feature.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor1MinPosition register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor1MinPosition.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that specifies the limit of the accumulated steps for the negative movement of motor 1. The device will not let the motor move further than this value. A value equal to 0 disables the feature.
    /// </summary>
    [DisplayName("TimestampedMotor1MinPositionPayload")]
    [Description("Creates a timestamped message payload that specifies the limit of the accumulated steps for the negative movement of motor 1. The device will not let the motor move further than this value. A value equal to 0 disables the feature.")]
    public partial class CreateTimestampedMotor1MinPositionPayload : CreateMotor1MinPositionPayload
    {
        /// <summary>
        /// Creates a timestamped message that specifies the limit of the accumulated steps for the negative movement of motor 1. The device will not let the motor move further than this value. A value equal to 0 disables the feature.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor1MinPosition register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor1MinPosition.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that specifies the limit of the accumulated steps for the negative movement of motor 2. The device will not let the motor move further than this value. A value equal to 0 disables the feature.
    /// </summary>
    [DisplayName("Motor2MinPositionPayload")]
    [Description("Creates a message payload that specifies the limit of the accumulated steps for the negative movement of motor 2. The device will not let the motor move further than this value. A value equal to 0 disables the feature.")]
    public partial class CreateMotor2MinPositionPayload
    {
        /// <summary>
        /// Gets or sets the value that specifies the limit of the accumulated steps for the negative movement of motor 2. The device will not let the motor move further than this value. A value equal to 0 disables the feature.
        /// </summary>
        [Description("The value that specifies the limit of the accumulated steps for the negative movement of motor 2. The device will not let the motor move further than this value. A value equal to 0 disables the feature.")]
        public int Motor2MinPosition { get; set; }

        /// <summary>
        /// Creates a message payload for the Motor2MinPosition register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public int GetPayload()
        {
            return Motor2MinPosition;
        }

        /// <summary>
        /// Creates a message that specifies the limit of the accumulated steps for the negative movement of motor 2. The device will not let the motor move further than this value. A value equal to 0 disables the feature.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor2MinPosition register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor2MinPosition.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that specifies the limit of the accumulated steps for the negative movement of motor 2. The device will not let the motor move further than this value. A value equal to 0 disables the feature.
    /// </summary>
    [DisplayName("TimestampedMotor2MinPositionPayload")]
    [Description("Creates a timestamped message payload that specifies the limit of the accumulated steps for the negative movement of motor 2. The device will not let the motor move further than this value. A value equal to 0 disables the feature.")]
    public partial class CreateTimestampedMotor2MinPositionPayload : CreateMotor2MinPositionPayload
    {
        /// <summary>
        /// Creates a timestamped message that specifies the limit of the accumulated steps for the negative movement of motor 2. The device will not let the motor move further than this value. A value equal to 0 disables the feature.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor2MinPosition register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor2MinPosition.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that specifies the limit of the accumulated steps for the negative movement of motor 3. The device will not let the motor move further than this value. A value equal to 0 disables the feature.
    /// </summary>
    [DisplayName("Motor3MinPositionPayload")]
    [Description("Creates a message payload that specifies the limit of the accumulated steps for the negative movement of motor 3. The device will not let the motor move further than this value. A value equal to 0 disables the feature.")]
    public partial class CreateMotor3MinPositionPayload
    {
        /// <summary>
        /// Gets or sets the value that specifies the limit of the accumulated steps for the negative movement of motor 3. The device will not let the motor move further than this value. A value equal to 0 disables the feature.
        /// </summary>
        [Description("The value that specifies the limit of the accumulated steps for the negative movement of motor 3. The device will not let the motor move further than this value. A value equal to 0 disables the feature.")]
        public int Motor3MinPosition { get; set; }

        /// <summary>
        /// Creates a message payload for the Motor3MinPosition register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public int GetPayload()
        {
            return Motor3MinPosition;
        }

        /// <summary>
        /// Creates a message that specifies the limit of the accumulated steps for the negative movement of motor 3. The device will not let the motor move further than this value. A value equal to 0 disables the feature.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor3MinPosition register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor3MinPosition.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that specifies the limit of the accumulated steps for the negative movement of motor 3. The device will not let the motor move further than this value. A value equal to 0 disables the feature.
    /// </summary>
    [DisplayName("TimestampedMotor3MinPositionPayload")]
    [Description("Creates a timestamped message payload that specifies the limit of the accumulated steps for the negative movement of motor 3. The device will not let the motor move further than this value. A value equal to 0 disables the feature.")]
    public partial class CreateTimestampedMotor3MinPositionPayload : CreateMotor3MinPositionPayload
    {
        /// <summary>
        /// Creates a timestamped message that specifies the limit of the accumulated steps for the negative movement of motor 3. The device will not let the motor move further than this value. A value equal to 0 disables the feature.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor3MinPosition register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor3MinPosition.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that runs all motors continuously at the step interval (us) given by this array, without acceleration ramp; the sign gives the direction and 0 stops. Since firmware 1.0 speed changes and stops take effect within 1 ms, a direction change stops the motor before reversing, travel limits are honoured, and the write is refused if the pulse rates of all moving motors would exceed the CPU budget.
    /// </summary>
    [DisplayName("StepRelativePayload")]
    [Description("Creates a message payload that runs all motors continuously at the step interval (us) given by this array, without acceleration ramp; the sign gives the direction and 0 stops. Since firmware 1.0 speed changes and stops take effect within 1 ms, a direction change stops the motor before reversing, travel limits are honoured, and the write is refused if the pulse rates of all moving motors would exceed the CPU budget.")]
    public partial class CreateStepRelativePayload
    {
        /// <summary>
        /// Gets or sets a value that starts the movement of motor 0 with the step interval defined by this register. The value's signal defines the direction.
        /// </summary>
        [Description("Starts the movement of motor 0 with the step interval defined by this register. The value's signal defines the direction.")]
        public int Motor0 { get; set; }

        /// <summary>
        /// Gets or sets a value that starts the movement of motor 1 with the step interval defined by this register. The value's signal defines the direction.
        /// </summary>
        [Description("Starts the movement of motor 1 with the step interval defined by this register. The value's signal defines the direction.")]
        public int Motor1 { get; set; }

        /// <summary>
        /// Gets or sets a value that starts the movement of motor 2 with the step interval defined by this register. The value's signal defines the direction.
        /// </summary>
        [Description("Starts the movement of motor 2 with the step interval defined by this register. The value's signal defines the direction.")]
        public int Motor2 { get; set; }

        /// <summary>
        /// Gets or sets a value that starts the movement of motor 3 with the step interval defined by this register. The value's signal defines the direction.
        /// </summary>
        [Description("Starts the movement of motor 3 with the step interval defined by this register. The value's signal defines the direction.")]
        public int Motor3 { get; set; }

        /// <summary>
        /// Creates a message payload for the StepRelative register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public StepRelativePayload GetPayload()
        {
            StepRelativePayload value;
            value.Motor0 = Motor0;
            value.Motor1 = Motor1;
            value.Motor2 = Motor2;
            value.Motor3 = Motor3;
            return value;
        }

        /// <summary>
        /// Creates a message that runs all motors continuously at the step interval (us) given by this array, without acceleration ramp; the sign gives the direction and 0 stops. Since firmware 1.0 speed changes and stops take effect within 1 ms, a direction change stops the motor before reversing, travel limits are honoured, and the write is refused if the pulse rates of all moving motors would exceed the CPU budget.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the StepRelative register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.StepRelative.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that runs all motors continuously at the step interval (us) given by this array, without acceleration ramp; the sign gives the direction and 0 stops. Since firmware 1.0 speed changes and stops take effect within 1 ms, a direction change stops the motor before reversing, travel limits are honoured, and the write is refused if the pulse rates of all moving motors would exceed the CPU budget.
    /// </summary>
    [DisplayName("TimestampedStepRelativePayload")]
    [Description("Creates a timestamped message payload that runs all motors continuously at the step interval (us) given by this array, without acceleration ramp; the sign gives the direction and 0 stops. Since firmware 1.0 speed changes and stops take effect within 1 ms, a direction change stops the motor before reversing, travel limits are honoured, and the write is refused if the pulse rates of all moving motors would exceed the CPU budget.")]
    public partial class CreateTimestampedStepRelativePayload : CreateStepRelativePayload
    {
        /// <summary>
        /// Creates a timestamped message that runs all motors continuously at the step interval (us) given by this array, without acceleration ramp; the sign gives the direction and 0 stops. Since firmware 1.0 speed changes and stops take effect within 1 ms, a direction change stops the motor before reversing, travel limits are honoured, and the write is refused if the pulse rates of all moving motors would exceed the CPU budget.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the StepRelative register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.StepRelative.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that runs motor 0 continuously at the step interval (us) given by this register, without acceleration ramp. The sign gives the direction and 0 stops. See StepRelative for the firmware 1.0 behaviour.
    /// </summary>
    [DisplayName("Motor0StepRelativePayload")]
    [Description("Creates a message payload that runs motor 0 continuously at the step interval (us) given by this register, without acceleration ramp. The sign gives the direction and 0 stops. See StepRelative for the firmware 1.0 behaviour.")]
    public partial class CreateMotor0StepRelativePayload
    {
        /// <summary>
        /// Gets or sets the value that runs motor 0 continuously at the step interval (us) given by this register, without acceleration ramp. The sign gives the direction and 0 stops. See StepRelative for the firmware 1.0 behaviour.
        /// </summary>
        [Description("The value that runs motor 0 continuously at the step interval (us) given by this register, without acceleration ramp. The sign gives the direction and 0 stops. See StepRelative for the firmware 1.0 behaviour.")]
        public int Motor0StepRelative { get; set; }

        /// <summary>
        /// Creates a message payload for the Motor0StepRelative register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public int GetPayload()
        {
            return Motor0StepRelative;
        }

        /// <summary>
        /// Creates a message that runs motor 0 continuously at the step interval (us) given by this register, without acceleration ramp. The sign gives the direction and 0 stops. See StepRelative for the firmware 1.0 behaviour.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor0StepRelative register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor0StepRelative.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that runs motor 0 continuously at the step interval (us) given by this register, without acceleration ramp. The sign gives the direction and 0 stops. See StepRelative for the firmware 1.0 behaviour.
    /// </summary>
    [DisplayName("TimestampedMotor0StepRelativePayload")]
    [Description("Creates a timestamped message payload that runs motor 0 continuously at the step interval (us) given by this register, without acceleration ramp. The sign gives the direction and 0 stops. See StepRelative for the firmware 1.0 behaviour.")]
    public partial class CreateTimestampedMotor0StepRelativePayload : CreateMotor0StepRelativePayload
    {
        /// <summary>
        /// Creates a timestamped message that runs motor 0 continuously at the step interval (us) given by this register, without acceleration ramp. The sign gives the direction and 0 stops. See StepRelative for the firmware 1.0 behaviour.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor0StepRelative register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor0StepRelative.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that runs motor 1 continuously at the step interval (us) given by this register, without acceleration ramp. The sign gives the direction and 0 stops. See StepRelative for the firmware 1.0 behaviour.
    /// </summary>
    [DisplayName("Motor1StepRelativePayload")]
    [Description("Creates a message payload that runs motor 1 continuously at the step interval (us) given by this register, without acceleration ramp. The sign gives the direction and 0 stops. See StepRelative for the firmware 1.0 behaviour.")]
    public partial class CreateMotor1StepRelativePayload
    {
        /// <summary>
        /// Gets or sets the value that runs motor 1 continuously at the step interval (us) given by this register, without acceleration ramp. The sign gives the direction and 0 stops. See StepRelative for the firmware 1.0 behaviour.
        /// </summary>
        [Description("The value that runs motor 1 continuously at the step interval (us) given by this register, without acceleration ramp. The sign gives the direction and 0 stops. See StepRelative for the firmware 1.0 behaviour.")]
        public int Motor1StepRelative { get; set; }

        /// <summary>
        /// Creates a message payload for the Motor1StepRelative register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public int GetPayload()
        {
            return Motor1StepRelative;
        }

        /// <summary>
        /// Creates a message that runs motor 1 continuously at the step interval (us) given by this register, without acceleration ramp. The sign gives the direction and 0 stops. See StepRelative for the firmware 1.0 behaviour.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor1StepRelative register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor1StepRelative.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that runs motor 1 continuously at the step interval (us) given by this register, without acceleration ramp. The sign gives the direction and 0 stops. See StepRelative for the firmware 1.0 behaviour.
    /// </summary>
    [DisplayName("TimestampedMotor1StepRelativePayload")]
    [Description("Creates a timestamped message payload that runs motor 1 continuously at the step interval (us) given by this register, without acceleration ramp. The sign gives the direction and 0 stops. See StepRelative for the firmware 1.0 behaviour.")]
    public partial class CreateTimestampedMotor1StepRelativePayload : CreateMotor1StepRelativePayload
    {
        /// <summary>
        /// Creates a timestamped message that runs motor 1 continuously at the step interval (us) given by this register, without acceleration ramp. The sign gives the direction and 0 stops. See StepRelative for the firmware 1.0 behaviour.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor1StepRelative register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor1StepRelative.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that runs motor 2 continuously at the step interval (us) given by this register, without acceleration ramp. The sign gives the direction and 0 stops. See StepRelative for the firmware 1.0 behaviour.
    /// </summary>
    [DisplayName("Motor2StepRelativePayload")]
    [Description("Creates a message payload that runs motor 2 continuously at the step interval (us) given by this register, without acceleration ramp. The sign gives the direction and 0 stops. See StepRelative for the firmware 1.0 behaviour.")]
    public partial class CreateMotor2StepRelativePayload
    {
        /// <summary>
        /// Gets or sets the value that runs motor 2 continuously at the step interval (us) given by this register, without acceleration ramp. The sign gives the direction and 0 stops. See StepRelative for the firmware 1.0 behaviour.
        /// </summary>
        [Description("The value that runs motor 2 continuously at the step interval (us) given by this register, without acceleration ramp. The sign gives the direction and 0 stops. See StepRelative for the firmware 1.0 behaviour.")]
        public int Motor2StepRelative { get; set; }

        /// <summary>
        /// Creates a message payload for the Motor2StepRelative register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public int GetPayload()
        {
            return Motor2StepRelative;
        }

        /// <summary>
        /// Creates a message that runs motor 2 continuously at the step interval (us) given by this register, without acceleration ramp. The sign gives the direction and 0 stops. See StepRelative for the firmware 1.0 behaviour.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor2StepRelative register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor2StepRelative.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that runs motor 2 continuously at the step interval (us) given by this register, without acceleration ramp. The sign gives the direction and 0 stops. See StepRelative for the firmware 1.0 behaviour.
    /// </summary>
    [DisplayName("TimestampedMotor2StepRelativePayload")]
    [Description("Creates a timestamped message payload that runs motor 2 continuously at the step interval (us) given by this register, without acceleration ramp. The sign gives the direction and 0 stops. See StepRelative for the firmware 1.0 behaviour.")]
    public partial class CreateTimestampedMotor2StepRelativePayload : CreateMotor2StepRelativePayload
    {
        /// <summary>
        /// Creates a timestamped message that runs motor 2 continuously at the step interval (us) given by this register, without acceleration ramp. The sign gives the direction and 0 stops. See StepRelative for the firmware 1.0 behaviour.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor2StepRelative register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor2StepRelative.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that runs motor 3 continuously at the step interval (us) given by this register, without acceleration ramp. The sign gives the direction and 0 stops. See StepRelative for the firmware 1.0 behaviour.
    /// </summary>
    [DisplayName("Motor3StepRelativePayload")]
    [Description("Creates a message payload that runs motor 3 continuously at the step interval (us) given by this register, without acceleration ramp. The sign gives the direction and 0 stops. See StepRelative for the firmware 1.0 behaviour.")]
    public partial class CreateMotor3StepRelativePayload
    {
        /// <summary>
        /// Gets or sets the value that runs motor 3 continuously at the step interval (us) given by this register, without acceleration ramp. The sign gives the direction and 0 stops. See StepRelative for the firmware 1.0 behaviour.
        /// </summary>
        [Description("The value that runs motor 3 continuously at the step interval (us) given by this register, without acceleration ramp. The sign gives the direction and 0 stops. See StepRelative for the firmware 1.0 behaviour.")]
        public int Motor3StepRelative { get; set; }

        /// <summary>
        /// Creates a message payload for the Motor3StepRelative register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public int GetPayload()
        {
            return Motor3StepRelative;
        }

        /// <summary>
        /// Creates a message that runs motor 3 continuously at the step interval (us) given by this register, without acceleration ramp. The sign gives the direction and 0 stops. See StepRelative for the firmware 1.0 behaviour.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor3StepRelative register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor3StepRelative.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that runs motor 3 continuously at the step interval (us) given by this register, without acceleration ramp. The sign gives the direction and 0 stops. See StepRelative for the firmware 1.0 behaviour.
    /// </summary>
    [DisplayName("TimestampedMotor3StepRelativePayload")]
    [Description("Creates a timestamped message payload that runs motor 3 continuously at the step interval (us) given by this register, without acceleration ramp. The sign gives the direction and 0 stops. See StepRelative for the firmware 1.0 behaviour.")]
    public partial class CreateTimestampedMotor3StepRelativePayload : CreateMotor3StepRelativePayload
    {
        /// <summary>
        /// Creates a timestamped message that runs motor 3 continuously at the step interval (us) given by this register, without acceleration ramp. The sign gives the direction and 0 stops. See StepRelative for the firmware 1.0 behaviour.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor3StepRelative register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor3StepRelative.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that stops the motors selected in the bit-mask immediately.
    /// </summary>
    [DisplayName("StopMotorsPayload")]
    [Description("Creates a message payload that stops the motors selected in the bit-mask immediately.")]
    public partial class CreateStopMotorsPayload
    {
        /// <summary>
        /// Gets or sets the value that stops the motors selected in the bit-mask immediately.
        /// </summary>
        [Description("The value that stops the motors selected in the bit-mask immediately.")]
        public StepperMotors StopMotors { get; set; }

        /// <summary>
        /// Creates a message payload for the StopMotors register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public StepperMotors GetPayload()
        {
            return StopMotors;
        }

        /// <summary>
        /// Creates a message that stops the motors selected in the bit-mask immediately.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the StopMotors register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.StopMotors.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that stops the motors selected in the bit-mask immediately.
    /// </summary>
    [DisplayName("TimestampedStopMotorsPayload")]
    [Description("Creates a timestamped message payload that stops the motors selected in the bit-mask immediately.")]
    public partial class CreateTimestampedStopMotorsPayload : CreateStopMotorsPayload
    {
        /// <summary>
        /// Creates a timestamped message that stops the motors selected in the bit-mask immediately.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the StopMotors register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.StopMotors.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that resets the encoder.
    /// </summary>
    [DisplayName("ResetEncodersPayload")]
    [Description("Creates a message payload that resets the encoder.")]
    public partial class CreateResetEncodersPayload
    {
        /// <summary>
        /// Gets or sets the value that resets the encoder.
        /// </summary>
        [Description("The value that resets the encoder.")]
        public QuadratureEncoders ResetEncoders { get; set; }

        /// <summary>
        /// Creates a message payload for the ResetEncoders register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public QuadratureEncoders GetPayload()
        {
            return ResetEncoders;
        }

        /// <summary>
        /// Creates a message that resets the encoder.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the ResetEncoders register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.ResetEncoders.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that resets the encoder.
    /// </summary>
    [DisplayName("TimestampedResetEncodersPayload")]
    [Description("Creates a timestamped message payload that resets the encoder.")]
    public partial class CreateTimestampedResetEncodersPayload : CreateResetEncodersPayload
    {
        /// <summary>
        /// Creates a timestamped message that resets the encoder.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the ResetEncoders register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.ResetEncoders.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that triggers a quick movement on motors 1 and/or 2 using the Quick* settings. Since firmware 1.0 this runs the same trapezoidal engine as MoveRelative; the write is refused if the move would exceed the CPU budget (see Motor0Acceleration).
    /// </summary>
    [DisplayName("TriggerQuickMovementPayload")]
    [Description("Creates a message payload that triggers a quick movement on motors 1 and/or 2 using the Quick* settings. Since firmware 1.0 this runs the same trapezoidal engine as MoveRelative; the write is refused if the move would exceed the CPU budget (see Motor0Acceleration).")]
    public partial class CreateTriggerQuickMovementPayload
    {
        /// <summary>
        /// Gets or sets the value that triggers a quick movement on motors 1 and/or 2 using the Quick* settings. Since firmware 1.0 this runs the same trapezoidal engine as MoveRelative; the write is refused if the move would exceed the CPU budget (see Motor0Acceleration).
        /// </summary>
        [Description("The value that triggers a quick movement on motors 1 and/or 2 using the Quick* settings. Since firmware 1.0 this runs the same trapezoidal engine as MoveRelative; the write is refused if the move would exceed the CPU budget (see Motor0Acceleration).")]
        public StepperMotors TriggerQuickMovement { get; set; }

        /// <summary>
        /// Creates a message payload for the TriggerQuickMovement register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public StepperMotors GetPayload()
        {
            return TriggerQuickMovement;
        }

        /// <summary>
        /// Creates a message that triggers a quick movement on motors 1 and/or 2 using the Quick* settings. Since firmware 1.0 this runs the same trapezoidal engine as MoveRelative; the write is refused if the move would exceed the CPU budget (see Motor0Acceleration).
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the TriggerQuickMovement register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.TriggerQuickMovement.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that triggers a quick movement on motors 1 and/or 2 using the Quick* settings. Since firmware 1.0 this runs the same trapezoidal engine as MoveRelative; the write is refused if the move would exceed the CPU budget (see Motor0Acceleration).
    /// </summary>
    [DisplayName("TimestampedTriggerQuickMovementPayload")]
    [Description("Creates a timestamped message payload that triggers a quick movement on motors 1 and/or 2 using the Quick* settings. Since firmware 1.0 this runs the same trapezoidal engine as MoveRelative; the write is refused if the move would exceed the CPU budget (see Motor0Acceleration).")]
    public partial class CreateTimestampedTriggerQuickMovementPayload : CreateTriggerQuickMovementPayload
    {
        /// <summary>
        /// Creates a timestamped message that triggers a quick movement on motors 1 and/or 2 using the Quick* settings. Since firmware 1.0 this runs the same trapezoidal engine as MoveRelative; the write is refused if the move would exceed the CPU budget (see Motor0Acceleration).
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the TriggerQuickMovement register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.TriggerQuickMovement.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that sets the distance travelled per pulse, in micrometers, for quick movements of motor 1 (e.g. 1.25 for 8 microsteps on a 2 mm lead).
    /// </summary>
    [DisplayName("Motor1QuickMovementPulseDistancePayload")]
    [Description("Creates a message payload that sets the distance travelled per pulse, in micrometers, for quick movements of motor 1 (e.g. 1.25 for 8 microsteps on a 2 mm lead).")]
    public partial class CreateMotor1QuickMovementPulseDistancePayload
    {
        /// <summary>
        /// Gets or sets the value that sets the distance travelled per pulse, in micrometers, for quick movements of motor 1 (e.g. 1.25 for 8 microsteps on a 2 mm lead).
        /// </summary>
        [Description("The value that sets the distance travelled per pulse, in micrometers, for quick movements of motor 1 (e.g. 1.25 for 8 microsteps on a 2 mm lead).")]
        public float Motor1QuickMovementPulseDistance { get; set; }

        /// <summary>
        /// Creates a message payload for the Motor1QuickMovementPulseDistance register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public float GetPayload()
        {
            return Motor1QuickMovementPulseDistance;
        }

        /// <summary>
        /// Creates a message that sets the distance travelled per pulse, in micrometers, for quick movements of motor 1 (e.g. 1.25 for 8 microsteps on a 2 mm lead).
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor1QuickMovementPulseDistance register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor1QuickMovementPulseDistance.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that sets the distance travelled per pulse, in micrometers, for quick movements of motor 1 (e.g. 1.25 for 8 microsteps on a 2 mm lead).
    /// </summary>
    [DisplayName("TimestampedMotor1QuickMovementPulseDistancePayload")]
    [Description("Creates a timestamped message payload that sets the distance travelled per pulse, in micrometers, for quick movements of motor 1 (e.g. 1.25 for 8 microsteps on a 2 mm lead).")]
    public partial class CreateTimestampedMotor1QuickMovementPulseDistancePayload : CreateMotor1QuickMovementPulseDistancePayload
    {
        /// <summary>
        /// Creates a timestamped message that sets the distance travelled per pulse, in micrometers, for quick movements of motor 1 (e.g. 1.25 for 8 microsteps on a 2 mm lead).
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor1QuickMovementPulseDistance register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor1QuickMovementPulseDistance.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that sets the distance travelled per pulse, in micrometers, for quick movements of motor 2.
    /// </summary>
    [DisplayName("Motor2QuickMovementPulseDistancePayload")]
    [Description("Creates a message payload that sets the distance travelled per pulse, in micrometers, for quick movements of motor 2.")]
    public partial class CreateMotor2QuickMovementPulseDistancePayload
    {
        /// <summary>
        /// Gets or sets the value that sets the distance travelled per pulse, in micrometers, for quick movements of motor 2.
        /// </summary>
        [Description("The value that sets the distance travelled per pulse, in micrometers, for quick movements of motor 2.")]
        public float Motor2QuickMovementPulseDistance { get; set; }

        /// <summary>
        /// Creates a message payload for the Motor2QuickMovementPulseDistance register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public float GetPayload()
        {
            return Motor2QuickMovementPulseDistance;
        }

        /// <summary>
        /// Creates a message that sets the distance travelled per pulse, in micrometers, for quick movements of motor 2.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor2QuickMovementPulseDistance register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor2QuickMovementPulseDistance.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that sets the distance travelled per pulse, in micrometers, for quick movements of motor 2.
    /// </summary>
    [DisplayName("TimestampedMotor2QuickMovementPulseDistancePayload")]
    [Description("Creates a timestamped message payload that sets the distance travelled per pulse, in micrometers, for quick movements of motor 2.")]
    public partial class CreateTimestampedMotor2QuickMovementPulseDistancePayload : CreateMotor2QuickMovementPulseDistancePayload
    {
        /// <summary>
        /// Creates a timestamped message that sets the distance travelled per pulse, in micrometers, for quick movements of motor 2.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor2QuickMovementPulseDistance register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor2QuickMovementPulseDistance.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that sets the target speed for a quick movement, in millimeters per second, for the Motor 1.
    /// </summary>
    [DisplayName("Motor1QuickMovementNominalSpeedPayload")]
    [Description("Creates a message payload that sets the target speed for a quick movement, in millimeters per second, for the Motor 1.")]
    public partial class CreateMotor1QuickMovementNominalSpeedPayload
    {
        /// <summary>
        /// Gets or sets the value that sets the target speed for a quick movement, in millimeters per second, for the Motor 1.
        /// </summary>
        [Description("The value that sets the target speed for a quick movement, in millimeters per second, for the Motor 1.")]
        public float Motor1QuickMovementNominalSpeed { get; set; }

        /// <summary>
        /// Creates a message payload for the Motor1QuickMovementNominalSpeed register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public float GetPayload()
        {
            return Motor1QuickMovementNominalSpeed;
        }

        /// <summary>
        /// Creates a message that sets the target speed for a quick movement, in millimeters per second, for the Motor 1.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor1QuickMovementNominalSpeed register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor1QuickMovementNominalSpeed.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that sets the target speed for a quick movement, in millimeters per second, for the Motor 1.
    /// </summary>
    [DisplayName("TimestampedMotor1QuickMovementNominalSpeedPayload")]
    [Description("Creates a timestamped message payload that sets the target speed for a quick movement, in millimeters per second, for the Motor 1.")]
    public partial class CreateTimestampedMotor1QuickMovementNominalSpeedPayload : CreateMotor1QuickMovementNominalSpeedPayload
    {
        /// <summary>
        /// Creates a timestamped message that sets the target speed for a quick movement, in millimeters per second, for the Motor 1.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor1QuickMovementNominalSpeed register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor1QuickMovementNominalSpeed.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that sets the target speed for a quick movement, in millimeters per second, for the Motor 2.
    /// </summary>
    [DisplayName("Motor2QuickMovementNominalSpeedPayload")]
    [Description("Creates a message payload that sets the target speed for a quick movement, in millimeters per second, for the Motor 2.")]
    public partial class CreateMotor2QuickMovementNominalSpeedPayload
    {
        /// <summary>
        /// Gets or sets the value that sets the target speed for a quick movement, in millimeters per second, for the Motor 2.
        /// </summary>
        [Description("The value that sets the target speed for a quick movement, in millimeters per second, for the Motor 2.")]
        public float Motor2QuickMovementNominalSpeed { get; set; }

        /// <summary>
        /// Creates a message payload for the Motor2QuickMovementNominalSpeed register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public float GetPayload()
        {
            return Motor2QuickMovementNominalSpeed;
        }

        /// <summary>
        /// Creates a message that sets the target speed for a quick movement, in millimeters per second, for the Motor 2.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor2QuickMovementNominalSpeed register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor2QuickMovementNominalSpeed.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that sets the target speed for a quick movement, in millimeters per second, for the Motor 2.
    /// </summary>
    [DisplayName("TimestampedMotor2QuickMovementNominalSpeedPayload")]
    [Description("Creates a timestamped message payload that sets the target speed for a quick movement, in millimeters per second, for the Motor 2.")]
    public partial class CreateTimestampedMotor2QuickMovementNominalSpeedPayload : CreateMotor2QuickMovementNominalSpeedPayload
    {
        /// <summary>
        /// Creates a timestamped message that sets the target speed for a quick movement, in millimeters per second, for the Motor 2.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor2QuickMovementNominalSpeed register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor2QuickMovementNominalSpeed.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that sets the initial speed for a quick movement, in millimeters per second, for the Motor 1.
    /// </summary>
    [DisplayName("Motor1QuickMovementInitialSpeedPayload")]
    [Description("Creates a message payload that sets the initial speed for a quick movement, in millimeters per second, for the Motor 1.")]
    public partial class CreateMotor1QuickMovementInitialSpeedPayload
    {
        /// <summary>
        /// Gets or sets the value that sets the initial speed for a quick movement, in millimeters per second, for the Motor 1.
        /// </summary>
        [Description("The value that sets the initial speed for a quick movement, in millimeters per second, for the Motor 1.")]
        public float Motor1QuickMovementInitialSpeed { get; set; }

        /// <summary>
        /// Creates a message payload for the Motor1QuickMovementInitialSpeed register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public float GetPayload()
        {
            return Motor1QuickMovementInitialSpeed;
        }

        /// <summary>
        /// Creates a message that sets the initial speed for a quick movement, in millimeters per second, for the Motor 1.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor1QuickMovementInitialSpeed register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor1QuickMovementInitialSpeed.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that sets the initial speed for a quick movement, in millimeters per second, for the Motor 1.
    /// </summary>
    [DisplayName("TimestampedMotor1QuickMovementInitialSpeedPayload")]
    [Description("Creates a timestamped message payload that sets the initial speed for a quick movement, in millimeters per second, for the Motor 1.")]
    public partial class CreateTimestampedMotor1QuickMovementInitialSpeedPayload : CreateMotor1QuickMovementInitialSpeedPayload
    {
        /// <summary>
        /// Creates a timestamped message that sets the initial speed for a quick movement, in millimeters per second, for the Motor 1.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor1QuickMovementInitialSpeed register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor1QuickMovementInitialSpeed.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that sets the initial speed for a quick movement, in millimeters per second, for the Motor 2.
    /// </summary>
    [DisplayName("Motor2QuickMovementInitialSpeedPayload")]
    [Description("Creates a message payload that sets the initial speed for a quick movement, in millimeters per second, for the Motor 2.")]
    public partial class CreateMotor2QuickMovementInitialSpeedPayload
    {
        /// <summary>
        /// Gets or sets the value that sets the initial speed for a quick movement, in millimeters per second, for the Motor 2.
        /// </summary>
        [Description("The value that sets the initial speed for a quick movement, in millimeters per second, for the Motor 2.")]
        public float Motor2QuickMovementInitialSpeed { get; set; }

        /// <summary>
        /// Creates a message payload for the Motor2QuickMovementInitialSpeed register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public float GetPayload()
        {
            return Motor2QuickMovementInitialSpeed;
        }

        /// <summary>
        /// Creates a message that sets the initial speed for a quick movement, in millimeters per second, for the Motor 2.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor2QuickMovementInitialSpeed register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor2QuickMovementInitialSpeed.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that sets the initial speed for a quick movement, in millimeters per second, for the Motor 2.
    /// </summary>
    [DisplayName("TimestampedMotor2QuickMovementInitialSpeedPayload")]
    [Description("Creates a timestamped message payload that sets the initial speed for a quick movement, in millimeters per second, for the Motor 2.")]
    public partial class CreateTimestampedMotor2QuickMovementInitialSpeedPayload : CreateMotor2QuickMovementInitialSpeedPayload
    {
        /// <summary>
        /// Creates a timestamped message that sets the initial speed for a quick movement, in millimeters per second, for the Motor 2.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor2QuickMovementInitialSpeed register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor2QuickMovementInitialSpeed.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that sets the acceleration for a quick movement, in meters per second^2, for the Motor 1.
    /// </summary>
    [DisplayName("Motor1QuickMovementAccelerationPayload")]
    [Description("Creates a message payload that sets the acceleration for a quick movement, in meters per second^2, for the Motor 1.")]
    public partial class CreateMotor1QuickMovementAccelerationPayload
    {
        /// <summary>
        /// Gets or sets the value that sets the acceleration for a quick movement, in meters per second^2, for the Motor 1.
        /// </summary>
        [Description("The value that sets the acceleration for a quick movement, in meters per second^2, for the Motor 1.")]
        public float Motor1QuickMovementAcceleration { get; set; }

        /// <summary>
        /// Creates a message payload for the Motor1QuickMovementAcceleration register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public float GetPayload()
        {
            return Motor1QuickMovementAcceleration;
        }

        /// <summary>
        /// Creates a message that sets the acceleration for a quick movement, in meters per second^2, for the Motor 1.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor1QuickMovementAcceleration register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor1QuickMovementAcceleration.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that sets the acceleration for a quick movement, in meters per second^2, for the Motor 1.
    /// </summary>
    [DisplayName("TimestampedMotor1QuickMovementAccelerationPayload")]
    [Description("Creates a timestamped message payload that sets the acceleration for a quick movement, in meters per second^2, for the Motor 1.")]
    public partial class CreateTimestampedMotor1QuickMovementAccelerationPayload : CreateMotor1QuickMovementAccelerationPayload
    {
        /// <summary>
        /// Creates a timestamped message that sets the acceleration for a quick movement, in meters per second^2, for the Motor 1.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor1QuickMovementAcceleration register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor1QuickMovementAcceleration.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that sets the acceleration for a quick movement, in meters per second^2, for the Motor 2.
    /// </summary>
    [DisplayName("Motor2QuickMovementAccelerationPayload")]
    [Description("Creates a message payload that sets the acceleration for a quick movement, in meters per second^2, for the Motor 2.")]
    public partial class CreateMotor2QuickMovementAccelerationPayload
    {
        /// <summary>
        /// Gets or sets the value that sets the acceleration for a quick movement, in meters per second^2, for the Motor 2.
        /// </summary>
        [Description("The value that sets the acceleration for a quick movement, in meters per second^2, for the Motor 2.")]
        public float Motor2QuickMovementAcceleration { get; set; }

        /// <summary>
        /// Creates a message payload for the Motor2QuickMovementAcceleration register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public float GetPayload()
        {
            return Motor2QuickMovementAcceleration;
        }

        /// <summary>
        /// Creates a message that sets the acceleration for a quick movement, in meters per second^2, for the Motor 2.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor2QuickMovementAcceleration register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor2QuickMovementAcceleration.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that sets the acceleration for a quick movement, in meters per second^2, for the Motor 2.
    /// </summary>
    [DisplayName("TimestampedMotor2QuickMovementAccelerationPayload")]
    [Description("Creates a timestamped message payload that sets the acceleration for a quick movement, in meters per second^2, for the Motor 2.")]
    public partial class CreateTimestampedMotor2QuickMovementAccelerationPayload : CreateMotor2QuickMovementAccelerationPayload
    {
        /// <summary>
        /// Creates a timestamped message that sets the acceleration for a quick movement, in meters per second^2, for the Motor 2.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor2QuickMovementAcceleration register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor2QuickMovementAcceleration.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that sets the travel distance of a quick movement, in millimeters, for the Motor 1.
    /// </summary>
    [DisplayName("Motor1QuickMovementDistancePayload")]
    [Description("Creates a message payload that sets the travel distance of a quick movement, in millimeters, for the Motor 1.")]
    public partial class CreateMotor1QuickMovementDistancePayload
    {
        /// <summary>
        /// Gets or sets the value that sets the travel distance of a quick movement, in millimeters, for the Motor 1.
        /// </summary>
        [Description("The value that sets the travel distance of a quick movement, in millimeters, for the Motor 1.")]
        public float Motor1QuickMovementDistance { get; set; }

        /// <summary>
        /// Creates a message payload for the Motor1QuickMovementDistance register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public float GetPayload()
        {
            return Motor1QuickMovementDistance;
        }

        /// <summary>
        /// Creates a message that sets the travel distance of a quick movement, in millimeters, for the Motor 1.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor1QuickMovementDistance register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor1QuickMovementDistance.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that sets the travel distance of a quick movement, in millimeters, for the Motor 1.
    /// </summary>
    [DisplayName("TimestampedMotor1QuickMovementDistancePayload")]
    [Description("Creates a timestamped message payload that sets the travel distance of a quick movement, in millimeters, for the Motor 1.")]
    public partial class CreateTimestampedMotor1QuickMovementDistancePayload : CreateMotor1QuickMovementDistancePayload
    {
        /// <summary>
        /// Creates a timestamped message that sets the travel distance of a quick movement, in millimeters, for the Motor 1.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor1QuickMovementDistance register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor1QuickMovementDistance.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that sets the travel distance of a quick movement, in millimeters, for the Motor 2.
    /// </summary>
    [DisplayName("Motor2QuickMovementDistancePayload")]
    [Description("Creates a message payload that sets the travel distance of a quick movement, in millimeters, for the Motor 2.")]
    public partial class CreateMotor2QuickMovementDistancePayload
    {
        /// <summary>
        /// Gets or sets the value that sets the travel distance of a quick movement, in millimeters, for the Motor 2.
        /// </summary>
        [Description("The value that sets the travel distance of a quick movement, in millimeters, for the Motor 2.")]
        public float Motor2QuickMovementDistance { get; set; }

        /// <summary>
        /// Creates a message payload for the Motor2QuickMovementDistance register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public float GetPayload()
        {
            return Motor2QuickMovementDistance;
        }

        /// <summary>
        /// Creates a message that sets the travel distance of a quick movement, in millimeters, for the Motor 2.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor2QuickMovementDistance register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor2QuickMovementDistance.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that sets the travel distance of a quick movement, in millimeters, for the Motor 2.
    /// </summary>
    [DisplayName("TimestampedMotor2QuickMovementDistancePayload")]
    [Description("Creates a timestamped message payload that sets the travel distance of a quick movement, in millimeters, for the Motor 2.")]
    public partial class CreateTimestampedMotor2QuickMovementDistancePayload : CreateMotor2QuickMovementDistancePayload
    {
        /// <summary>
        /// Creates a timestamped message that sets the travel distance of a quick movement, in millimeters, for the Motor 2.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor2QuickMovementDistance register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor2QuickMovementDistance.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that acceleration of motor 0 in steps per second squared, used by every move. The motor accelerates from the speed given by Motor0MaximumStepInterval to the speed given by Motor0StepInterval, cruises, and decelerates symmetrically (trapezoidal profile). Moves are refused when the pulse rates of all moving motors together exceed the device's CPU budget: each motor costs about 2.5 us per pulse and the total must stay below 30% of the CPU (e.g. one motor at 10 us between pulses, or four at 34 us).
    /// </summary>
    [DisplayName("Motor0AccelerationPayload")]
    [Description("Creates a message payload that acceleration of motor 0 in steps per second squared, used by every move. The motor accelerates from the speed given by Motor0MaximumStepInterval to the speed given by Motor0StepInterval, cruises, and decelerates symmetrically (trapezoidal profile). Moves are refused when the pulse rates of all moving motors together exceed the device's CPU budget: each motor costs about 2.5 us per pulse and the total must stay below 30% of the CPU (e.g. one motor at 10 us between pulses, or four at 34 us).")]
    public partial class CreateMotor0AccelerationPayload
    {
        /// <summary>
        /// Gets or sets the value that acceleration of motor 0 in steps per second squared, used by every move. The motor accelerates from the speed given by Motor0MaximumStepInterval to the speed given by Motor0StepInterval, cruises, and decelerates symmetrically (trapezoidal profile). Moves are refused when the pulse rates of all moving motors together exceed the device's CPU budget: each motor costs about 2.5 us per pulse and the total must stay below 30% of the CPU (e.g. one motor at 10 us between pulses, or four at 34 us).
        /// </summary>
        [Range(min: 1, max: long.MaxValue)]
        [Editor(DesignTypes.NumericUpDownEditor, DesignTypes.UITypeEditor)]
        [Description("The value that acceleration of motor 0 in steps per second squared, used by every move. The motor accelerates from the speed given by Motor0MaximumStepInterval to the speed given by Motor0StepInterval, cruises, and decelerates symmetrically (trapezoidal profile). Moves are refused when the pulse rates of all moving motors together exceed the device's CPU budget: each motor costs about 2.5 us per pulse and the total must stay below 30% of the CPU (e.g. one motor at 10 us between pulses, or four at 34 us).")]
        public uint Motor0Acceleration { get; set; } = 17778;

        /// <summary>
        /// Creates a message payload for the Motor0Acceleration register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public uint GetPayload()
        {
            return Motor0Acceleration;
        }

        /// <summary>
        /// Creates a message that acceleration of motor 0 in steps per second squared, used by every move. The motor accelerates from the speed given by Motor0MaximumStepInterval to the speed given by Motor0StepInterval, cruises, and decelerates symmetrically (trapezoidal profile). Moves are refused when the pulse rates of all moving motors together exceed the device's CPU budget: each motor costs about 2.5 us per pulse and the total must stay below 30% of the CPU (e.g. one motor at 10 us between pulses, or four at 34 us).
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor0Acceleration register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor0Acceleration.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that acceleration of motor 0 in steps per second squared, used by every move. The motor accelerates from the speed given by Motor0MaximumStepInterval to the speed given by Motor0StepInterval, cruises, and decelerates symmetrically (trapezoidal profile). Moves are refused when the pulse rates of all moving motors together exceed the device's CPU budget: each motor costs about 2.5 us per pulse and the total must stay below 30% of the CPU (e.g. one motor at 10 us between pulses, or four at 34 us).
    /// </summary>
    [DisplayName("TimestampedMotor0AccelerationPayload")]
    [Description("Creates a timestamped message payload that acceleration of motor 0 in steps per second squared, used by every move. The motor accelerates from the speed given by Motor0MaximumStepInterval to the speed given by Motor0StepInterval, cruises, and decelerates symmetrically (trapezoidal profile). Moves are refused when the pulse rates of all moving motors together exceed the device's CPU budget: each motor costs about 2.5 us per pulse and the total must stay below 30% of the CPU (e.g. one motor at 10 us between pulses, or four at 34 us).")]
    public partial class CreateTimestampedMotor0AccelerationPayload : CreateMotor0AccelerationPayload
    {
        /// <summary>
        /// Creates a timestamped message that acceleration of motor 0 in steps per second squared, used by every move. The motor accelerates from the speed given by Motor0MaximumStepInterval to the speed given by Motor0StepInterval, cruises, and decelerates symmetrically (trapezoidal profile). Moves are refused when the pulse rates of all moving motors together exceed the device's CPU budget: each motor costs about 2.5 us per pulse and the total must stay below 30% of the CPU (e.g. one motor at 10 us between pulses, or four at 34 us).
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor0Acceleration register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor0Acceleration.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that acceleration of motor 1 in steps per second squared, used by every move.
    /// </summary>
    [DisplayName("Motor1AccelerationPayload")]
    [Description("Creates a message payload that acceleration of motor 1 in steps per second squared, used by every move.")]
    public partial class CreateMotor1AccelerationPayload
    {
        /// <summary>
        /// Gets or sets the value that acceleration of motor 1 in steps per second squared, used by every move.
        /// </summary>
        [Range(min: 1, max: long.MaxValue)]
        [Editor(DesignTypes.NumericUpDownEditor, DesignTypes.UITypeEditor)]
        [Description("The value that acceleration of motor 1 in steps per second squared, used by every move.")]
        public uint Motor1Acceleration { get; set; } = 17778;

        /// <summary>
        /// Creates a message payload for the Motor1Acceleration register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public uint GetPayload()
        {
            return Motor1Acceleration;
        }

        /// <summary>
        /// Creates a message that acceleration of motor 1 in steps per second squared, used by every move.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor1Acceleration register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor1Acceleration.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that acceleration of motor 1 in steps per second squared, used by every move.
    /// </summary>
    [DisplayName("TimestampedMotor1AccelerationPayload")]
    [Description("Creates a timestamped message payload that acceleration of motor 1 in steps per second squared, used by every move.")]
    public partial class CreateTimestampedMotor1AccelerationPayload : CreateMotor1AccelerationPayload
    {
        /// <summary>
        /// Creates a timestamped message that acceleration of motor 1 in steps per second squared, used by every move.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor1Acceleration register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor1Acceleration.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that acceleration of motor 2 in steps per second squared, used by every move.
    /// </summary>
    [DisplayName("Motor2AccelerationPayload")]
    [Description("Creates a message payload that acceleration of motor 2 in steps per second squared, used by every move.")]
    public partial class CreateMotor2AccelerationPayload
    {
        /// <summary>
        /// Gets or sets the value that acceleration of motor 2 in steps per second squared, used by every move.
        /// </summary>
        [Range(min: 1, max: long.MaxValue)]
        [Editor(DesignTypes.NumericUpDownEditor, DesignTypes.UITypeEditor)]
        [Description("The value that acceleration of motor 2 in steps per second squared, used by every move.")]
        public uint Motor2Acceleration { get; set; } = 17778;

        /// <summary>
        /// Creates a message payload for the Motor2Acceleration register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public uint GetPayload()
        {
            return Motor2Acceleration;
        }

        /// <summary>
        /// Creates a message that acceleration of motor 2 in steps per second squared, used by every move.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor2Acceleration register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor2Acceleration.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that acceleration of motor 2 in steps per second squared, used by every move.
    /// </summary>
    [DisplayName("TimestampedMotor2AccelerationPayload")]
    [Description("Creates a timestamped message payload that acceleration of motor 2 in steps per second squared, used by every move.")]
    public partial class CreateTimestampedMotor2AccelerationPayload : CreateMotor2AccelerationPayload
    {
        /// <summary>
        /// Creates a timestamped message that acceleration of motor 2 in steps per second squared, used by every move.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor2Acceleration register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor2Acceleration.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that acceleration of motor 3 in steps per second squared, used by every move.
    /// </summary>
    [DisplayName("Motor3AccelerationPayload")]
    [Description("Creates a message payload that acceleration of motor 3 in steps per second squared, used by every move.")]
    public partial class CreateMotor3AccelerationPayload
    {
        /// <summary>
        /// Gets or sets the value that acceleration of motor 3 in steps per second squared, used by every move.
        /// </summary>
        [Range(min: 1, max: long.MaxValue)]
        [Editor(DesignTypes.NumericUpDownEditor, DesignTypes.UITypeEditor)]
        [Description("The value that acceleration of motor 3 in steps per second squared, used by every move.")]
        public uint Motor3Acceleration { get; set; } = 17778;

        /// <summary>
        /// Creates a message payload for the Motor3Acceleration register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public uint GetPayload()
        {
            return Motor3Acceleration;
        }

        /// <summary>
        /// Creates a message that acceleration of motor 3 in steps per second squared, used by every move.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the Motor3Acceleration register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.Motor3Acceleration.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that acceleration of motor 3 in steps per second squared, used by every move.
    /// </summary>
    [DisplayName("TimestampedMotor3AccelerationPayload")]
    [Description("Creates a timestamped message payload that acceleration of motor 3 in steps per second squared, used by every move.")]
    public partial class CreateTimestampedMotor3AccelerationPayload : CreateMotor3AccelerationPayload
    {
        /// <summary>
        /// Creates a timestamped message that acceleration of motor 3 in steps per second squared, used by every move.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the Motor3Acceleration register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.Motor3Acceleration.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that starts homing the motors in the bit mask against the endstop configured in HomingConfig. Each motor runs its own sequence: if the sensor is already triggered it first moves away until it releases (at most 4 x HomingBackoff pulses), then searches toward it at HomingStepInterval (at most HomingSearchDistance pulses), backs off by HomingBackoff pulses, and approaches again at HomingSlowStepInterval (at most 2 x HomingBackoff pulses). The sensor is caught in an interrupt and the motor stops at the next pulse; that point becomes position 0. A motor that is moving is stopped first. Motors already homing are not restarted, so a later write can add motors while others are still homing. The write is refused if a selected driver is disabled, its HomingSearchDistance is 0, or the motors would exceed the CPU budget (see Motor0Acceleration). While homing, the motor's travel limits are ignored (the limit registers are not changed), moves written to it are refused, InputNOpMode stops do not apply to it, and it emits no MotorStopped events; the outcome is reported by HomingState. StopMotors cancels homing, and DisableDigitalInputs is refused for an endstop input in use. Acceleration and start speed come from MotorNAcceleration and MotorNMaximumStepInterval.
    /// </summary>
    [DisplayName("HomeMotorsPayload")]
    [Description("Creates a message payload that starts homing the motors in the bit mask against the endstop configured in HomingConfig. Each motor runs its own sequence: if the sensor is already triggered it first moves away until it releases (at most 4 x HomingBackoff pulses), then searches toward it at HomingStepInterval (at most HomingSearchDistance pulses), backs off by HomingBackoff pulses, and approaches again at HomingSlowStepInterval (at most 2 x HomingBackoff pulses). The sensor is caught in an interrupt and the motor stops at the next pulse; that point becomes position 0. A motor that is moving is stopped first. Motors already homing are not restarted, so a later write can add motors while others are still homing. The write is refused if a selected driver is disabled, its HomingSearchDistance is 0, or the motors would exceed the CPU budget (see Motor0Acceleration). While homing, the motor's travel limits are ignored (the limit registers are not changed), moves written to it are refused, InputNOpMode stops do not apply to it, and it emits no MotorStopped events; the outcome is reported by HomingState. StopMotors cancels homing, and DisableDigitalInputs is refused for an endstop input in use. Acceleration and start speed come from MotorNAcceleration and MotorNMaximumStepInterval.")]
    public partial class CreateHomeMotorsPayload
    {
        /// <summary>
        /// Gets or sets the value that starts homing the motors in the bit mask against the endstop configured in HomingConfig. Each motor runs its own sequence: if the sensor is already triggered it first moves away until it releases (at most 4 x HomingBackoff pulses), then searches toward it at HomingStepInterval (at most HomingSearchDistance pulses), backs off by HomingBackoff pulses, and approaches again at HomingSlowStepInterval (at most 2 x HomingBackoff pulses). The sensor is caught in an interrupt and the motor stops at the next pulse; that point becomes position 0. A motor that is moving is stopped first. Motors already homing are not restarted, so a later write can add motors while others are still homing. The write is refused if a selected driver is disabled, its HomingSearchDistance is 0, or the motors would exceed the CPU budget (see Motor0Acceleration). While homing, the motor's travel limits are ignored (the limit registers are not changed), moves written to it are refused, InputNOpMode stops do not apply to it, and it emits no MotorStopped events; the outcome is reported by HomingState. StopMotors cancels homing, and DisableDigitalInputs is refused for an endstop input in use. Acceleration and start speed come from MotorNAcceleration and MotorNMaximumStepInterval.
        /// </summary>
        [Description("The value that starts homing the motors in the bit mask against the endstop configured in HomingConfig. Each motor runs its own sequence: if the sensor is already triggered it first moves away until it releases (at most 4 x HomingBackoff pulses), then searches toward it at HomingStepInterval (at most HomingSearchDistance pulses), backs off by HomingBackoff pulses, and approaches again at HomingSlowStepInterval (at most 2 x HomingBackoff pulses). The sensor is caught in an interrupt and the motor stops at the next pulse; that point becomes position 0. A motor that is moving is stopped first. Motors already homing are not restarted, so a later write can add motors while others are still homing. The write is refused if a selected driver is disabled, its HomingSearchDistance is 0, or the motors would exceed the CPU budget (see Motor0Acceleration). While homing, the motor's travel limits are ignored (the limit registers are not changed), moves written to it are refused, InputNOpMode stops do not apply to it, and it emits no MotorStopped events; the outcome is reported by HomingState. StopMotors cancels homing, and DisableDigitalInputs is refused for an endstop input in use. Acceleration and start speed come from MotorNAcceleration and MotorNMaximumStepInterval.")]
        public StepperMotors HomeMotors { get; set; }

        /// <summary>
        /// Creates a message payload for the HomeMotors register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public StepperMotors GetPayload()
        {
            return HomeMotors;
        }

        /// <summary>
        /// Creates a message that starts homing the motors in the bit mask against the endstop configured in HomingConfig. Each motor runs its own sequence: if the sensor is already triggered it first moves away until it releases (at most 4 x HomingBackoff pulses), then searches toward it at HomingStepInterval (at most HomingSearchDistance pulses), backs off by HomingBackoff pulses, and approaches again at HomingSlowStepInterval (at most 2 x HomingBackoff pulses). The sensor is caught in an interrupt and the motor stops at the next pulse; that point becomes position 0. A motor that is moving is stopped first. Motors already homing are not restarted, so a later write can add motors while others are still homing. The write is refused if a selected driver is disabled, its HomingSearchDistance is 0, or the motors would exceed the CPU budget (see Motor0Acceleration). While homing, the motor's travel limits are ignored (the limit registers are not changed), moves written to it are refused, InputNOpMode stops do not apply to it, and it emits no MotorStopped events; the outcome is reported by HomingState. StopMotors cancels homing, and DisableDigitalInputs is refused for an endstop input in use. Acceleration and start speed come from MotorNAcceleration and MotorNMaximumStepInterval.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the HomeMotors register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.HomeMotors.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that starts homing the motors in the bit mask against the endstop configured in HomingConfig. Each motor runs its own sequence: if the sensor is already triggered it first moves away until it releases (at most 4 x HomingBackoff pulses), then searches toward it at HomingStepInterval (at most HomingSearchDistance pulses), backs off by HomingBackoff pulses, and approaches again at HomingSlowStepInterval (at most 2 x HomingBackoff pulses). The sensor is caught in an interrupt and the motor stops at the next pulse; that point becomes position 0. A motor that is moving is stopped first. Motors already homing are not restarted, so a later write can add motors while others are still homing. The write is refused if a selected driver is disabled, its HomingSearchDistance is 0, or the motors would exceed the CPU budget (see Motor0Acceleration). While homing, the motor's travel limits are ignored (the limit registers are not changed), moves written to it are refused, InputNOpMode stops do not apply to it, and it emits no MotorStopped events; the outcome is reported by HomingState. StopMotors cancels homing, and DisableDigitalInputs is refused for an endstop input in use. Acceleration and start speed come from MotorNAcceleration and MotorNMaximumStepInterval.
    /// </summary>
    [DisplayName("TimestampedHomeMotorsPayload")]
    [Description("Creates a timestamped message payload that starts homing the motors in the bit mask against the endstop configured in HomingConfig. Each motor runs its own sequence: if the sensor is already triggered it first moves away until it releases (at most 4 x HomingBackoff pulses), then searches toward it at HomingStepInterval (at most HomingSearchDistance pulses), backs off by HomingBackoff pulses, and approaches again at HomingSlowStepInterval (at most 2 x HomingBackoff pulses). The sensor is caught in an interrupt and the motor stops at the next pulse; that point becomes position 0. A motor that is moving is stopped first. Motors already homing are not restarted, so a later write can add motors while others are still homing. The write is refused if a selected driver is disabled, its HomingSearchDistance is 0, or the motors would exceed the CPU budget (see Motor0Acceleration). While homing, the motor's travel limits are ignored (the limit registers are not changed), moves written to it are refused, InputNOpMode stops do not apply to it, and it emits no MotorStopped events; the outcome is reported by HomingState. StopMotors cancels homing, and DisableDigitalInputs is refused for an endstop input in use. Acceleration and start speed come from MotorNAcceleration and MotorNMaximumStepInterval.")]
    public partial class CreateTimestampedHomeMotorsPayload : CreateHomeMotorsPayload
    {
        /// <summary>
        /// Creates a timestamped message that starts homing the motors in the bit mask against the endstop configured in HomingConfig. Each motor runs its own sequence: if the sensor is already triggered it first moves away until it releases (at most 4 x HomingBackoff pulses), then searches toward it at HomingStepInterval (at most HomingSearchDistance pulses), backs off by HomingBackoff pulses, and approaches again at HomingSlowStepInterval (at most 2 x HomingBackoff pulses). The sensor is caught in an interrupt and the motor stops at the next pulse; that point becomes position 0. A motor that is moving is stopped first. Motors already homing are not restarted, so a later write can add motors while others are still homing. The write is refused if a selected driver is disabled, its HomingSearchDistance is 0, or the motors would exceed the CPU budget (see Motor0Acceleration). While homing, the motor's travel limits are ignored (the limit registers are not changed), moves written to it are refused, InputNOpMode stops do not apply to it, and it emits no MotorStopped events; the outcome is reported by HomingState. StopMotors cancels homing, and DisableDigitalInputs is refused for an endstop input in use. Acceleration and start speed come from MotorNAcceleration and MotorNMaximumStepInterval.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the HomeMotors register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.HomeMotors.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that homing state of all motors, emitted whenever it changes. A motor is homed after a successful homing; it is no longer homed when homing starts again, fails or is cancelled, when its driver is disabled, or on a driver error or emergency stop.
    /// </summary>
    [DisplayName("HomingStatePayload")]
    [Description("Creates a message payload that homing state of all motors, emitted whenever it changes. A motor is homed after a successful homing; it is no longer homed when homing starts again, fails or is cancelled, when its driver is disabled, or on a driver error or emergency stop.")]
    public partial class CreateHomingStatePayload
    {
        /// <summary>
        /// Gets or sets a value that specifies which motors are homed (position 0 is the endstop).
        /// </summary>
        [Description("Specifies which motors are homed (position 0 is the endstop).")]
        public StepperMotors Homed { get; set; }

        /// <summary>
        /// Gets or sets a value that specifies which motors are homing now.
        /// </summary>
        [Description("Specifies which motors are homing now.")]
        public StepperMotors Homing { get; set; }

        /// <summary>
        /// Creates a message payload for the HomingState register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public HomingStatePayload GetPayload()
        {
            HomingStatePayload value;
            value.Homed = Homed;
            value.Homing = Homing;
            return value;
        }

        /// <summary>
        /// Creates a message that homing state of all motors, emitted whenever it changes. A motor is homed after a successful homing; it is no longer homed when homing starts again, fails or is cancelled, when its driver is disabled, or on a driver error or emergency stop.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the HomingState register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.HomingState.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that homing state of all motors, emitted whenever it changes. A motor is homed after a successful homing; it is no longer homed when homing starts again, fails or is cancelled, when its driver is disabled, or on a driver error or emergency stop.
    /// </summary>
    [DisplayName("TimestampedHomingStatePayload")]
    [Description("Creates a timestamped message payload that homing state of all motors, emitted whenever it changes. A motor is homed after a successful homing; it is no longer homed when homing starts again, fails or is cancelled, when its driver is disabled, or on a driver error or emergency stop.")]
    public partial class CreateTimestampedHomingStatePayload : CreateHomingStatePayload
    {
        /// <summary>
        /// Creates a timestamped message that homing state of all motors, emitted whenever it changes. A motor is homed after a successful homing; it is no longer homed when homing starts again, fails or is cancelled, when its driver is disabled, or on a driver error or emergency stop.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the HomingState register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.HomingState.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that endstop configuration of each motor. Bits 0-1 select the digital input (0-3) wired to the endstop; bit 4 (0x10) set means the endstop is at the positive end of travel (default: negative end); bit 5 (0x20) set means the sensor pulls the line low when triggered (default: the line goes high when triggered). Homing enables the input's interrupt, and with it its DigitalInputState events. Default: motor n uses input n, negative end, active high.
    /// </summary>
    [DisplayName("HomingConfigPayload")]
    [Description("Creates a message payload that endstop configuration of each motor. Bits 0-1 select the digital input (0-3) wired to the endstop; bit 4 (0x10) set means the endstop is at the positive end of travel (default: negative end); bit 5 (0x20) set means the sensor pulls the line low when triggered (default: the line goes high when triggered). Homing enables the input's interrupt, and with it its DigitalInputState events. Default: motor n uses input n, negative end, active high.")]
    public partial class CreateHomingConfigPayload
    {
        /// <summary>
        /// Gets or sets a value that endstop configuration of motor 0.
        /// </summary>
        [Description("Endstop configuration of motor 0.")]
        public byte Motor0 { get; set; }

        /// <summary>
        /// Gets or sets a value that endstop configuration of motor 1.
        /// </summary>
        [Description("Endstop configuration of motor 1.")]
        public byte Motor1 { get; set; }

        /// <summary>
        /// Gets or sets a value that endstop configuration of motor 2.
        /// </summary>
        [Description("Endstop configuration of motor 2.")]
        public byte Motor2 { get; set; }

        /// <summary>
        /// Gets or sets a value that endstop configuration of motor 3.
        /// </summary>
        [Description("Endstop configuration of motor 3.")]
        public byte Motor3 { get; set; }

        /// <summary>
        /// Creates a message payload for the HomingConfig register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public HomingConfigPayload GetPayload()
        {
            HomingConfigPayload value;
            value.Motor0 = Motor0;
            value.Motor1 = Motor1;
            value.Motor2 = Motor2;
            value.Motor3 = Motor3;
            return value;
        }

        /// <summary>
        /// Creates a message that endstop configuration of each motor. Bits 0-1 select the digital input (0-3) wired to the endstop; bit 4 (0x10) set means the endstop is at the positive end of travel (default: negative end); bit 5 (0x20) set means the sensor pulls the line low when triggered (default: the line goes high when triggered). Homing enables the input's interrupt, and with it its DigitalInputState events. Default: motor n uses input n, negative end, active high.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the HomingConfig register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.HomingConfig.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that endstop configuration of each motor. Bits 0-1 select the digital input (0-3) wired to the endstop; bit 4 (0x10) set means the endstop is at the positive end of travel (default: negative end); bit 5 (0x20) set means the sensor pulls the line low when triggered (default: the line goes high when triggered). Homing enables the input's interrupt, and with it its DigitalInputState events. Default: motor n uses input n, negative end, active high.
    /// </summary>
    [DisplayName("TimestampedHomingConfigPayload")]
    [Description("Creates a timestamped message payload that endstop configuration of each motor. Bits 0-1 select the digital input (0-3) wired to the endstop; bit 4 (0x10) set means the endstop is at the positive end of travel (default: negative end); bit 5 (0x20) set means the sensor pulls the line low when triggered (default: the line goes high when triggered). Homing enables the input's interrupt, and with it its DigitalInputState events. Default: motor n uses input n, negative end, active high.")]
    public partial class CreateTimestampedHomingConfigPayload : CreateHomingConfigPayload
    {
        /// <summary>
        /// Creates a timestamped message that endstop configuration of each motor. Bits 0-1 select the digital input (0-3) wired to the endstop; bit 4 (0x10) set means the endstop is at the positive end of travel (default: negative end); bit 5 (0x20) set means the sensor pulls the line low when triggered (default: the line goes high when triggered). Homing enables the input's interrupt, and with it its DigitalInputState events. Default: motor n uses input n, negative end, active high.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the HomingConfig register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.HomingConfig.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that time between pulses, in microseconds, while searching for the endstop and backing off from it (default 100).
    /// </summary>
    [DisplayName("HomingStepIntervalPayload")]
    [Description("Creates a message payload that time between pulses, in microseconds, while searching for the endstop and backing off from it (default 100).")]
    public partial class CreateHomingStepIntervalPayload
    {
        /// <summary>
        /// Gets or sets a value that search step interval of motor 0, in microseconds.
        /// </summary>
        [Description("Search step interval of motor 0, in microseconds.")]
        public ushort Motor0 { get; set; }

        /// <summary>
        /// Gets or sets a value that search step interval of motor 1, in microseconds.
        /// </summary>
        [Description("Search step interval of motor 1, in microseconds.")]
        public ushort Motor1 { get; set; }

        /// <summary>
        /// Gets or sets a value that search step interval of motor 2, in microseconds.
        /// </summary>
        [Description("Search step interval of motor 2, in microseconds.")]
        public ushort Motor2 { get; set; }

        /// <summary>
        /// Gets or sets a value that search step interval of motor 3, in microseconds.
        /// </summary>
        [Description("Search step interval of motor 3, in microseconds.")]
        public ushort Motor3 { get; set; }

        /// <summary>
        /// Creates a message payload for the HomingStepInterval register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public HomingStepIntervalPayload GetPayload()
        {
            HomingStepIntervalPayload value;
            value.Motor0 = Motor0;
            value.Motor1 = Motor1;
            value.Motor2 = Motor2;
            value.Motor3 = Motor3;
            return value;
        }

        /// <summary>
        /// Creates a message that time between pulses, in microseconds, while searching for the endstop and backing off from it (default 100).
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the HomingStepInterval register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.HomingStepInterval.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that time between pulses, in microseconds, while searching for the endstop and backing off from it (default 100).
    /// </summary>
    [DisplayName("TimestampedHomingStepIntervalPayload")]
    [Description("Creates a timestamped message payload that time between pulses, in microseconds, while searching for the endstop and backing off from it (default 100).")]
    public partial class CreateTimestampedHomingStepIntervalPayload : CreateHomingStepIntervalPayload
    {
        /// <summary>
        /// Creates a timestamped message that time between pulses, in microseconds, while searching for the endstop and backing off from it (default 100).
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the HomingStepInterval register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.HomingStepInterval.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that time between pulses, in microseconds, for the final approach to the endstop (default 500). The motor always stops within one pulse of the sensor edge, but at speed the carriage leads the step count by up to tens of pulses, so a slow final approach is what makes position 0 repeatable.
    /// </summary>
    [DisplayName("HomingSlowStepIntervalPayload")]
    [Description("Creates a message payload that time between pulses, in microseconds, for the final approach to the endstop (default 500). The motor always stops within one pulse of the sensor edge, but at speed the carriage leads the step count by up to tens of pulses, so a slow final approach is what makes position 0 repeatable.")]
    public partial class CreateHomingSlowStepIntervalPayload
    {
        /// <summary>
        /// Gets or sets a value that final approach step interval of motor 0, in microseconds.
        /// </summary>
        [Description("Final approach step interval of motor 0, in microseconds.")]
        public ushort Motor0 { get; set; }

        /// <summary>
        /// Gets or sets a value that final approach step interval of motor 1, in microseconds.
        /// </summary>
        [Description("Final approach step interval of motor 1, in microseconds.")]
        public ushort Motor1 { get; set; }

        /// <summary>
        /// Gets or sets a value that final approach step interval of motor 2, in microseconds.
        /// </summary>
        [Description("Final approach step interval of motor 2, in microseconds.")]
        public ushort Motor2 { get; set; }

        /// <summary>
        /// Gets or sets a value that final approach step interval of motor 3, in microseconds.
        /// </summary>
        [Description("Final approach step interval of motor 3, in microseconds.")]
        public ushort Motor3 { get; set; }

        /// <summary>
        /// Creates a message payload for the HomingSlowStepInterval register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public HomingSlowStepIntervalPayload GetPayload()
        {
            HomingSlowStepIntervalPayload value;
            value.Motor0 = Motor0;
            value.Motor1 = Motor1;
            value.Motor2 = Motor2;
            value.Motor3 = Motor3;
            return value;
        }

        /// <summary>
        /// Creates a message that time between pulses, in microseconds, for the final approach to the endstop (default 500). The motor always stops within one pulse of the sensor edge, but at speed the carriage leads the step count by up to tens of pulses, so a slow final approach is what makes position 0 repeatable.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the HomingSlowStepInterval register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.HomingSlowStepInterval.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that time between pulses, in microseconds, for the final approach to the endstop (default 500). The motor always stops within one pulse of the sensor edge, but at speed the carriage leads the step count by up to tens of pulses, so a slow final approach is what makes position 0 repeatable.
    /// </summary>
    [DisplayName("TimestampedHomingSlowStepIntervalPayload")]
    [Description("Creates a timestamped message payload that time between pulses, in microseconds, for the final approach to the endstop (default 500). The motor always stops within one pulse of the sensor edge, but at speed the carriage leads the step count by up to tens of pulses, so a slow final approach is what makes position 0 repeatable.")]
    public partial class CreateTimestampedHomingSlowStepIntervalPayload : CreateHomingSlowStepIntervalPayload
    {
        /// <summary>
        /// Creates a timestamped message that time between pulses, in microseconds, for the final approach to the endstop (default 500). The motor always stops within one pulse of the sensor edge, but at speed the carriage leads the step count by up to tens of pulses, so a slow final approach is what makes position 0 repeatable.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the HomingSlowStepInterval register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.HomingSlowStepInterval.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that maximum number of pulses travelled while searching for the endstop; set it a little above the travel of the stage (e.g. 25600 = 32 mm at 1.25 um for a 30 mm stage). Homing fails if the sensor is not found within it. This is the only protection against a disconnected or dead endstop: an unplugged input reads as 'not triggered' for an active-high sensor, so the motor searches the full distance and pushes against the hard stop for whatever part of it lies beyond the travel. The default 0 refuses HomeMotors for that motor until it is set.
    /// </summary>
    [DisplayName("HomingSearchDistancePayload")]
    [Description("Creates a message payload that maximum number of pulses travelled while searching for the endstop; set it a little above the travel of the stage (e.g. 25600 = 32 mm at 1.25 um for a 30 mm stage). Homing fails if the sensor is not found within it. This is the only protection against a disconnected or dead endstop: an unplugged input reads as 'not triggered' for an active-high sensor, so the motor searches the full distance and pushes against the hard stop for whatever part of it lies beyond the travel. The default 0 refuses HomeMotors for that motor until it is set.")]
    public partial class CreateHomingSearchDistancePayload
    {
        /// <summary>
        /// Gets or sets a value that search distance of motor 0, in pulses.
        /// </summary>
        [Description("Search distance of motor 0, in pulses.")]
        public uint Motor0 { get; set; }

        /// <summary>
        /// Gets or sets a value that search distance of motor 1, in pulses.
        /// </summary>
        [Description("Search distance of motor 1, in pulses.")]
        public uint Motor1 { get; set; }

        /// <summary>
        /// Gets or sets a value that search distance of motor 2, in pulses.
        /// </summary>
        [Description("Search distance of motor 2, in pulses.")]
        public uint Motor2 { get; set; }

        /// <summary>
        /// Gets or sets a value that search distance of motor 3, in pulses.
        /// </summary>
        [Description("Search distance of motor 3, in pulses.")]
        public uint Motor3 { get; set; }

        /// <summary>
        /// Creates a message payload for the HomingSearchDistance register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public HomingSearchDistancePayload GetPayload()
        {
            HomingSearchDistancePayload value;
            value.Motor0 = Motor0;
            value.Motor1 = Motor1;
            value.Motor2 = Motor2;
            value.Motor3 = Motor3;
            return value;
        }

        /// <summary>
        /// Creates a message that maximum number of pulses travelled while searching for the endstop; set it a little above the travel of the stage (e.g. 25600 = 32 mm at 1.25 um for a 30 mm stage). Homing fails if the sensor is not found within it. This is the only protection against a disconnected or dead endstop: an unplugged input reads as 'not triggered' for an active-high sensor, so the motor searches the full distance and pushes against the hard stop for whatever part of it lies beyond the travel. The default 0 refuses HomeMotors for that motor until it is set.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the HomingSearchDistance register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.HomingSearchDistance.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that maximum number of pulses travelled while searching for the endstop; set it a little above the travel of the stage (e.g. 25600 = 32 mm at 1.25 um for a 30 mm stage). Homing fails if the sensor is not found within it. This is the only protection against a disconnected or dead endstop: an unplugged input reads as 'not triggered' for an active-high sensor, so the motor searches the full distance and pushes against the hard stop for whatever part of it lies beyond the travel. The default 0 refuses HomeMotors for that motor until it is set.
    /// </summary>
    [DisplayName("TimestampedHomingSearchDistancePayload")]
    [Description("Creates a timestamped message payload that maximum number of pulses travelled while searching for the endstop; set it a little above the travel of the stage (e.g. 25600 = 32 mm at 1.25 um for a 30 mm stage). Homing fails if the sensor is not found within it. This is the only protection against a disconnected or dead endstop: an unplugged input reads as 'not triggered' for an active-high sensor, so the motor searches the full distance and pushes against the hard stop for whatever part of it lies beyond the travel. The default 0 refuses HomeMotors for that motor until it is set.")]
    public partial class CreateTimestampedHomingSearchDistancePayload : CreateHomingSearchDistancePayload
    {
        /// <summary>
        /// Creates a timestamped message that maximum number of pulses travelled while searching for the endstop; set it a little above the travel of the stage (e.g. 25600 = 32 mm at 1.25 um for a 30 mm stage). Homing fails if the sensor is not found within it. This is the only protection against a disconnected or dead endstop: an unplugged input reads as 'not triggered' for an active-high sensor, so the motor searches the full distance and pushes against the hard stop for whatever part of it lies beyond the travel. The default 0 refuses HomeMotors for that motor until it is set.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the HomingSearchDistance register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.HomingSearchDistance.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a message payload
    /// that pulses to move away from the endstop between the search and the final approach (default 800). Must be larger than the sensor's hysteresis, or homing fails.
    /// </summary>
    [DisplayName("HomingBackoffPayload")]
    [Description("Creates a message payload that pulses to move away from the endstop between the search and the final approach (default 800). Must be larger than the sensor's hysteresis, or homing fails.")]
    public partial class CreateHomingBackoffPayload
    {
        /// <summary>
        /// Gets or sets a value that backoff of motor 0, in pulses.
        /// </summary>
        [Description("Backoff of motor 0, in pulses.")]
        public ushort Motor0 { get; set; }

        /// <summary>
        /// Gets or sets a value that backoff of motor 1, in pulses.
        /// </summary>
        [Description("Backoff of motor 1, in pulses.")]
        public ushort Motor1 { get; set; }

        /// <summary>
        /// Gets or sets a value that backoff of motor 2, in pulses.
        /// </summary>
        [Description("Backoff of motor 2, in pulses.")]
        public ushort Motor2 { get; set; }

        /// <summary>
        /// Gets or sets a value that backoff of motor 3, in pulses.
        /// </summary>
        [Description("Backoff of motor 3, in pulses.")]
        public ushort Motor3 { get; set; }

        /// <summary>
        /// Creates a message payload for the HomingBackoff register.
        /// </summary>
        /// <returns>The created message payload value.</returns>
        public HomingBackoffPayload GetPayload()
        {
            HomingBackoffPayload value;
            value.Motor0 = Motor0;
            value.Motor1 = Motor1;
            value.Motor2 = Motor2;
            value.Motor3 = Motor3;
            return value;
        }

        /// <summary>
        /// Creates a message that pulses to move away from the endstop between the search and the final approach (default 800). Must be larger than the sensor's hysteresis, or homing fails.
        /// </summary>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new message for the HomingBackoff register.</returns>
        public HarpMessage GetMessage(MessageType messageType)
        {
            return Harp.StepperDriver.HomingBackoff.FromPayload(messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents an operator that creates a timestamped message payload
    /// that pulses to move away from the endstop between the search and the final approach (default 800). Must be larger than the sensor's hysteresis, or homing fails.
    /// </summary>
    [DisplayName("TimestampedHomingBackoffPayload")]
    [Description("Creates a timestamped message payload that pulses to move away from the endstop between the search and the final approach (default 800). Must be larger than the sensor's hysteresis, or homing fails.")]
    public partial class CreateTimestampedHomingBackoffPayload : CreateHomingBackoffPayload
    {
        /// <summary>
        /// Creates a timestamped message that pulses to move away from the endstop between the search and the final approach (default 800). Must be larger than the sensor's hysteresis, or homing fails.
        /// </summary>
        /// <param name="timestamp">The timestamp of the message payload, in seconds.</param>
        /// <param name="messageType">Specifies the type of the created message.</param>
        /// <returns>A new timestamped message for the HomingBackoff register.</returns>
        public HarpMessage GetMessage(double timestamp, MessageType messageType)
        {
            return Harp.StepperDriver.HomingBackoff.FromPayload(timestamp, messageType, GetPayload());
        }
    }

    /// <summary>
    /// Represents the payload of the MotorStopped register.
    /// </summary>
    public struct MotorStoppedPayload
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MotorStoppedPayload"/> structure.
        /// </summary>
        /// <param name="state">Specifies which motors are currently stopped.</param>
        /// <param name="changed">Specifies which motor just stopped.</param>
        public MotorStoppedPayload(
            StepperMotors state,
            StepperMotors changed)
        {
            State = state;
            Changed = changed;
        }

        /// <summary>
        /// Specifies which motors are currently stopped.
        /// </summary>
        public StepperMotors State;

        /// <summary>
        /// Specifies which motor just stopped.
        /// </summary>
        public StepperMotors Changed;

        /// <summary>
        /// Returns a <see cref="string"/> that represents the payload of
        /// the MotorStopped register.
        /// </summary>
        /// <returns>
        /// A <see cref="string"/> that represents the payload of the
        /// MotorStopped register.
        /// </returns>
        public override string ToString()
        {
            return "MotorStoppedPayload { " +
                "State = " + State + ", " +
                "Changed = " + Changed + " " +
            "}";
        }
    }

    /// <summary>
    /// Represents the payload of the Encoders register.
    /// </summary>
    public struct EncodersPayload
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EncodersPayload"/> structure.
        /// </summary>
        /// <param name="encoder0">The quadrature counter on port ENC 0.</param>
        /// <param name="encoder1">The quadrature counter on port ENC 1.</param>
        /// <param name="encoder2">The quadrature counter on port ENC 2.</param>
        public EncodersPayload(
            short encoder0,
            short encoder1,
            short encoder2)
        {
            Encoder0 = encoder0;
            Encoder1 = encoder1;
            Encoder2 = encoder2;
        }

        /// <summary>
        /// The quadrature counter on port ENC 0.
        /// </summary>
        public short Encoder0;

        /// <summary>
        /// The quadrature counter on port ENC 1.
        /// </summary>
        public short Encoder1;

        /// <summary>
        /// The quadrature counter on port ENC 2.
        /// </summary>
        public short Encoder2;

        /// <summary>
        /// Returns a <see cref="string"/> that represents the payload of
        /// the Encoders register.
        /// </summary>
        /// <returns>
        /// A <see cref="string"/> that represents the payload of the
        /// Encoders register.
        /// </returns>
        public override string ToString()
        {
            return "EncodersPayload { " +
                "Encoder0 = " + Encoder0 + ", " +
                "Encoder1 = " + Encoder1 + ", " +
                "Encoder2 = " + Encoder2 + " " +
            "}";
        }
    }

    /// <summary>
    /// Represents the payload of the MoveRelative register.
    /// </summary>
    public struct MoveRelativePayload
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MoveRelativePayload"/> structure.
        /// </summary>
        /// <param name="motor0">Contains the number of steps used to move motor 0.</param>
        /// <param name="motor1">Contains the number of steps used to move motor 1.</param>
        /// <param name="motor2">Contains the number of steps used to move motor 2.</param>
        /// <param name="motor3">Contains the number of steps used to move motor 3.</param>
        public MoveRelativePayload(
            int motor0,
            int motor1,
            int motor2,
            int motor3)
        {
            Motor0 = motor0;
            Motor1 = motor1;
            Motor2 = motor2;
            Motor3 = motor3;
        }

        /// <summary>
        /// Contains the number of steps used to move motor 0.
        /// </summary>
        public int Motor0;

        /// <summary>
        /// Contains the number of steps used to move motor 1.
        /// </summary>
        public int Motor1;

        /// <summary>
        /// Contains the number of steps used to move motor 2.
        /// </summary>
        public int Motor2;

        /// <summary>
        /// Contains the number of steps used to move motor 3.
        /// </summary>
        public int Motor3;

        /// <summary>
        /// Returns a <see cref="string"/> that represents the payload of
        /// the MoveRelative register.
        /// </summary>
        /// <returns>
        /// A <see cref="string"/> that represents the payload of the
        /// MoveRelative register.
        /// </returns>
        public override string ToString()
        {
            return "MoveRelativePayload { " +
                "Motor0 = " + Motor0 + ", " +
                "Motor1 = " + Motor1 + ", " +
                "Motor2 = " + Motor2 + ", " +
                "Motor3 = " + Motor3 + " " +
            "}";
        }
    }

    /// <summary>
    /// Represents the payload of the MoveAbsolute register.
    /// </summary>
    public struct MoveAbsolutePayload
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MoveAbsolutePayload"/> structure.
        /// </summary>
        /// <param name="motor0">Contains the absolute position to move motor 0.</param>
        /// <param name="motor1">Contains the absolute position to move motor 1.</param>
        /// <param name="motor2">Contains the absolute position to move motor 2.</param>
        /// <param name="motor3">Contains the absolute position to move motor 3.</param>
        public MoveAbsolutePayload(
            int motor0,
            int motor1,
            int motor2,
            int motor3)
        {
            Motor0 = motor0;
            Motor1 = motor1;
            Motor2 = motor2;
            Motor3 = motor3;
        }

        /// <summary>
        /// Contains the absolute position to move motor 0.
        /// </summary>
        public int Motor0;

        /// <summary>
        /// Contains the absolute position to move motor 1.
        /// </summary>
        public int Motor1;

        /// <summary>
        /// Contains the absolute position to move motor 2.
        /// </summary>
        public int Motor2;

        /// <summary>
        /// Contains the absolute position to move motor 3.
        /// </summary>
        public int Motor3;

        /// <summary>
        /// Returns a <see cref="string"/> that represents the payload of
        /// the MoveAbsolute register.
        /// </summary>
        /// <returns>
        /// A <see cref="string"/> that represents the payload of the
        /// MoveAbsolute register.
        /// </returns>
        public override string ToString()
        {
            return "MoveAbsolutePayload { " +
                "Motor0 = " + Motor0 + ", " +
                "Motor1 = " + Motor1 + ", " +
                "Motor2 = " + Motor2 + ", " +
                "Motor3 = " + Motor3 + " " +
            "}";
        }
    }

    /// <summary>
    /// Represents the payload of the AccumulatedSteps register.
    /// </summary>
    public struct AccumulatedStepsPayload
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="AccumulatedStepsPayload"/> structure.
        /// </summary>
        /// <param name="motor0">Contains the accumulated steps of motor 0.</param>
        /// <param name="motor1">Contains the accumulated steps of motor 1.</param>
        /// <param name="motor2">Contains the accumulated steps of motor 2.</param>
        /// <param name="motor3">Contains the accumulated steps of motor 3.</param>
        public AccumulatedStepsPayload(
            int motor0,
            int motor1,
            int motor2,
            int motor3)
        {
            Motor0 = motor0;
            Motor1 = motor1;
            Motor2 = motor2;
            Motor3 = motor3;
        }

        /// <summary>
        /// Contains the accumulated steps of motor 0.
        /// </summary>
        public int Motor0;

        /// <summary>
        /// Contains the accumulated steps of motor 1.
        /// </summary>
        public int Motor1;

        /// <summary>
        /// Contains the accumulated steps of motor 2.
        /// </summary>
        public int Motor2;

        /// <summary>
        /// Contains the accumulated steps of motor 3.
        /// </summary>
        public int Motor3;

        /// <summary>
        /// Returns a <see cref="string"/> that represents the payload of
        /// the AccumulatedSteps register.
        /// </summary>
        /// <returns>
        /// A <see cref="string"/> that represents the payload of the
        /// AccumulatedSteps register.
        /// </returns>
        public override string ToString()
        {
            return "AccumulatedStepsPayload { " +
                "Motor0 = " + Motor0 + ", " +
                "Motor1 = " + Motor1 + ", " +
                "Motor2 = " + Motor2 + ", " +
                "Motor3 = " + Motor3 + " " +
            "}";
        }
    }

    /// <summary>
    /// Represents the payload of the MaxPosition register.
    /// </summary>
    public struct MaxPositionPayload
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MaxPositionPayload"/> structure.
        /// </summary>
        /// <param name="motor0">Defines the limit of the accumulated steps for the positive movement of motor 0. The device will not let the motor move further than this value.</param>
        /// <param name="motor1">Defines the limit of the accumulated steps for the positive movement of motor 1. The device will not let the motor move further than this value.</param>
        /// <param name="motor2">Defines the limit of the accumulated steps for the positive movement of motor 2. The device will not let the motor move further than this value.</param>
        /// <param name="motor3">Defines the limit of the accumulated steps for the positive movement of motor 3. The device will not let the motor move further than this value.</param>
        public MaxPositionPayload(
            int motor0,
            int motor1,
            int motor2,
            int motor3)
        {
            Motor0 = motor0;
            Motor1 = motor1;
            Motor2 = motor2;
            Motor3 = motor3;
        }

        /// <summary>
        /// Defines the limit of the accumulated steps for the positive movement of motor 0. The device will not let the motor move further than this value.
        /// </summary>
        public int Motor0;

        /// <summary>
        /// Defines the limit of the accumulated steps for the positive movement of motor 1. The device will not let the motor move further than this value.
        /// </summary>
        public int Motor1;

        /// <summary>
        /// Defines the limit of the accumulated steps for the positive movement of motor 2. The device will not let the motor move further than this value.
        /// </summary>
        public int Motor2;

        /// <summary>
        /// Defines the limit of the accumulated steps for the positive movement of motor 3. The device will not let the motor move further than this value.
        /// </summary>
        public int Motor3;

        /// <summary>
        /// Returns a <see cref="string"/> that represents the payload of
        /// the MaxPosition register.
        /// </summary>
        /// <returns>
        /// A <see cref="string"/> that represents the payload of the
        /// MaxPosition register.
        /// </returns>
        public override string ToString()
        {
            return "MaxPositionPayload { " +
                "Motor0 = " + Motor0 + ", " +
                "Motor1 = " + Motor1 + ", " +
                "Motor2 = " + Motor2 + ", " +
                "Motor3 = " + Motor3 + " " +
            "}";
        }
    }

    /// <summary>
    /// Represents the payload of the MinPosition register.
    /// </summary>
    public struct MinPositionPayload
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MinPositionPayload"/> structure.
        /// </summary>
        /// <param name="motor0">Defines the limit of the accumulated steps for the negative movement of motor 0. The device will not let the motor move further than this value.</param>
        /// <param name="motor1">Defines the limit of the accumulated steps for the negative movement of motor 1. The device will not let the motor move further than this value.</param>
        /// <param name="motor2">Defines the limit of the accumulated steps for the negative movement of motor 2. The device will not let the motor move further than this value.</param>
        /// <param name="motor3">Defines the limit of the accumulated steps for the negative movement of motor 3. The device will not let the motor move further than this value.</param>
        public MinPositionPayload(
            int motor0,
            int motor1,
            int motor2,
            int motor3)
        {
            Motor0 = motor0;
            Motor1 = motor1;
            Motor2 = motor2;
            Motor3 = motor3;
        }

        /// <summary>
        /// Defines the limit of the accumulated steps for the negative movement of motor 0. The device will not let the motor move further than this value.
        /// </summary>
        public int Motor0;

        /// <summary>
        /// Defines the limit of the accumulated steps for the negative movement of motor 1. The device will not let the motor move further than this value.
        /// </summary>
        public int Motor1;

        /// <summary>
        /// Defines the limit of the accumulated steps for the negative movement of motor 2. The device will not let the motor move further than this value.
        /// </summary>
        public int Motor2;

        /// <summary>
        /// Defines the limit of the accumulated steps for the negative movement of motor 3. The device will not let the motor move further than this value.
        /// </summary>
        public int Motor3;

        /// <summary>
        /// Returns a <see cref="string"/> that represents the payload of
        /// the MinPosition register.
        /// </summary>
        /// <returns>
        /// A <see cref="string"/> that represents the payload of the
        /// MinPosition register.
        /// </returns>
        public override string ToString()
        {
            return "MinPositionPayload { " +
                "Motor0 = " + Motor0 + ", " +
                "Motor1 = " + Motor1 + ", " +
                "Motor2 = " + Motor2 + ", " +
                "Motor3 = " + Motor3 + " " +
            "}";
        }
    }

    /// <summary>
    /// Represents the payload of the StepRelative register.
    /// </summary>
    public struct StepRelativePayload
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="StepRelativePayload"/> structure.
        /// </summary>
        /// <param name="motor0">Starts the movement of motor 0 with the step interval defined by this register. The value's signal defines the direction.</param>
        /// <param name="motor1">Starts the movement of motor 1 with the step interval defined by this register. The value's signal defines the direction.</param>
        /// <param name="motor2">Starts the movement of motor 2 with the step interval defined by this register. The value's signal defines the direction.</param>
        /// <param name="motor3">Starts the movement of motor 3 with the step interval defined by this register. The value's signal defines the direction.</param>
        public StepRelativePayload(
            int motor0,
            int motor1,
            int motor2,
            int motor3)
        {
            Motor0 = motor0;
            Motor1 = motor1;
            Motor2 = motor2;
            Motor3 = motor3;
        }

        /// <summary>
        /// Starts the movement of motor 0 with the step interval defined by this register. The value's signal defines the direction.
        /// </summary>
        public int Motor0;

        /// <summary>
        /// Starts the movement of motor 1 with the step interval defined by this register. The value's signal defines the direction.
        /// </summary>
        public int Motor1;

        /// <summary>
        /// Starts the movement of motor 2 with the step interval defined by this register. The value's signal defines the direction.
        /// </summary>
        public int Motor2;

        /// <summary>
        /// Starts the movement of motor 3 with the step interval defined by this register. The value's signal defines the direction.
        /// </summary>
        public int Motor3;

        /// <summary>
        /// Returns a <see cref="string"/> that represents the payload of
        /// the StepRelative register.
        /// </summary>
        /// <returns>
        /// A <see cref="string"/> that represents the payload of the
        /// StepRelative register.
        /// </returns>
        public override string ToString()
        {
            return "StepRelativePayload { " +
                "Motor0 = " + Motor0 + ", " +
                "Motor1 = " + Motor1 + ", " +
                "Motor2 = " + Motor2 + ", " +
                "Motor3 = " + Motor3 + " " +
            "}";
        }
    }

    /// <summary>
    /// Represents the payload of the HomingState register.
    /// </summary>
    public struct HomingStatePayload
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="HomingStatePayload"/> structure.
        /// </summary>
        /// <param name="homed">Specifies which motors are homed (position 0 is the endstop).</param>
        /// <param name="homing">Specifies which motors are homing now.</param>
        public HomingStatePayload(
            StepperMotors homed,
            StepperMotors homing)
        {
            Homed = homed;
            Homing = homing;
        }

        /// <summary>
        /// Specifies which motors are homed (position 0 is the endstop).
        /// </summary>
        public StepperMotors Homed;

        /// <summary>
        /// Specifies which motors are homing now.
        /// </summary>
        public StepperMotors Homing;

        /// <summary>
        /// Returns a <see cref="string"/> that represents the payload of
        /// the HomingState register.
        /// </summary>
        /// <returns>
        /// A <see cref="string"/> that represents the payload of the
        /// HomingState register.
        /// </returns>
        public override string ToString()
        {
            return "HomingStatePayload { " +
                "Homed = " + Homed + ", " +
                "Homing = " + Homing + " " +
            "}";
        }
    }

    /// <summary>
    /// Represents the payload of the HomingConfig register.
    /// </summary>
    public struct HomingConfigPayload
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="HomingConfigPayload"/> structure.
        /// </summary>
        /// <param name="motor0">Endstop configuration of motor 0.</param>
        /// <param name="motor1">Endstop configuration of motor 1.</param>
        /// <param name="motor2">Endstop configuration of motor 2.</param>
        /// <param name="motor3">Endstop configuration of motor 3.</param>
        public HomingConfigPayload(
            byte motor0,
            byte motor1,
            byte motor2,
            byte motor3)
        {
            Motor0 = motor0;
            Motor1 = motor1;
            Motor2 = motor2;
            Motor3 = motor3;
        }

        /// <summary>
        /// Endstop configuration of motor 0.
        /// </summary>
        public byte Motor0;

        /// <summary>
        /// Endstop configuration of motor 1.
        /// </summary>
        public byte Motor1;

        /// <summary>
        /// Endstop configuration of motor 2.
        /// </summary>
        public byte Motor2;

        /// <summary>
        /// Endstop configuration of motor 3.
        /// </summary>
        public byte Motor3;

        /// <summary>
        /// Returns a <see cref="string"/> that represents the payload of
        /// the HomingConfig register.
        /// </summary>
        /// <returns>
        /// A <see cref="string"/> that represents the payload of the
        /// HomingConfig register.
        /// </returns>
        public override string ToString()
        {
            return "HomingConfigPayload { " +
                "Motor0 = " + Motor0 + ", " +
                "Motor1 = " + Motor1 + ", " +
                "Motor2 = " + Motor2 + ", " +
                "Motor3 = " + Motor3 + " " +
            "}";
        }
    }

    /// <summary>
    /// Represents the payload of the HomingStepInterval register.
    /// </summary>
    public struct HomingStepIntervalPayload
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="HomingStepIntervalPayload"/> structure.
        /// </summary>
        /// <param name="motor0">Search step interval of motor 0, in microseconds.</param>
        /// <param name="motor1">Search step interval of motor 1, in microseconds.</param>
        /// <param name="motor2">Search step interval of motor 2, in microseconds.</param>
        /// <param name="motor3">Search step interval of motor 3, in microseconds.</param>
        public HomingStepIntervalPayload(
            ushort motor0,
            ushort motor1,
            ushort motor2,
            ushort motor3)
        {
            Motor0 = motor0;
            Motor1 = motor1;
            Motor2 = motor2;
            Motor3 = motor3;
        }

        /// <summary>
        /// Search step interval of motor 0, in microseconds.
        /// </summary>
        public ushort Motor0;

        /// <summary>
        /// Search step interval of motor 1, in microseconds.
        /// </summary>
        public ushort Motor1;

        /// <summary>
        /// Search step interval of motor 2, in microseconds.
        /// </summary>
        public ushort Motor2;

        /// <summary>
        /// Search step interval of motor 3, in microseconds.
        /// </summary>
        public ushort Motor3;

        /// <summary>
        /// Returns a <see cref="string"/> that represents the payload of
        /// the HomingStepInterval register.
        /// </summary>
        /// <returns>
        /// A <see cref="string"/> that represents the payload of the
        /// HomingStepInterval register.
        /// </returns>
        public override string ToString()
        {
            return "HomingStepIntervalPayload { " +
                "Motor0 = " + Motor0 + ", " +
                "Motor1 = " + Motor1 + ", " +
                "Motor2 = " + Motor2 + ", " +
                "Motor3 = " + Motor3 + " " +
            "}";
        }
    }

    /// <summary>
    /// Represents the payload of the HomingSlowStepInterval register.
    /// </summary>
    public struct HomingSlowStepIntervalPayload
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="HomingSlowStepIntervalPayload"/> structure.
        /// </summary>
        /// <param name="motor0">Final approach step interval of motor 0, in microseconds.</param>
        /// <param name="motor1">Final approach step interval of motor 1, in microseconds.</param>
        /// <param name="motor2">Final approach step interval of motor 2, in microseconds.</param>
        /// <param name="motor3">Final approach step interval of motor 3, in microseconds.</param>
        public HomingSlowStepIntervalPayload(
            ushort motor0,
            ushort motor1,
            ushort motor2,
            ushort motor3)
        {
            Motor0 = motor0;
            Motor1 = motor1;
            Motor2 = motor2;
            Motor3 = motor3;
        }

        /// <summary>
        /// Final approach step interval of motor 0, in microseconds.
        /// </summary>
        public ushort Motor0;

        /// <summary>
        /// Final approach step interval of motor 1, in microseconds.
        /// </summary>
        public ushort Motor1;

        /// <summary>
        /// Final approach step interval of motor 2, in microseconds.
        /// </summary>
        public ushort Motor2;

        /// <summary>
        /// Final approach step interval of motor 3, in microseconds.
        /// </summary>
        public ushort Motor3;

        /// <summary>
        /// Returns a <see cref="string"/> that represents the payload of
        /// the HomingSlowStepInterval register.
        /// </summary>
        /// <returns>
        /// A <see cref="string"/> that represents the payload of the
        /// HomingSlowStepInterval register.
        /// </returns>
        public override string ToString()
        {
            return "HomingSlowStepIntervalPayload { " +
                "Motor0 = " + Motor0 + ", " +
                "Motor1 = " + Motor1 + ", " +
                "Motor2 = " + Motor2 + ", " +
                "Motor3 = " + Motor3 + " " +
            "}";
        }
    }

    /// <summary>
    /// Represents the payload of the HomingSearchDistance register.
    /// </summary>
    public struct HomingSearchDistancePayload
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="HomingSearchDistancePayload"/> structure.
        /// </summary>
        /// <param name="motor0">Search distance of motor 0, in pulses.</param>
        /// <param name="motor1">Search distance of motor 1, in pulses.</param>
        /// <param name="motor2">Search distance of motor 2, in pulses.</param>
        /// <param name="motor3">Search distance of motor 3, in pulses.</param>
        public HomingSearchDistancePayload(
            uint motor0,
            uint motor1,
            uint motor2,
            uint motor3)
        {
            Motor0 = motor0;
            Motor1 = motor1;
            Motor2 = motor2;
            Motor3 = motor3;
        }

        /// <summary>
        /// Search distance of motor 0, in pulses.
        /// </summary>
        public uint Motor0;

        /// <summary>
        /// Search distance of motor 1, in pulses.
        /// </summary>
        public uint Motor1;

        /// <summary>
        /// Search distance of motor 2, in pulses.
        /// </summary>
        public uint Motor2;

        /// <summary>
        /// Search distance of motor 3, in pulses.
        /// </summary>
        public uint Motor3;

        /// <summary>
        /// Returns a <see cref="string"/> that represents the payload of
        /// the HomingSearchDistance register.
        /// </summary>
        /// <returns>
        /// A <see cref="string"/> that represents the payload of the
        /// HomingSearchDistance register.
        /// </returns>
        public override string ToString()
        {
            return "HomingSearchDistancePayload { " +
                "Motor0 = " + Motor0 + ", " +
                "Motor1 = " + Motor1 + ", " +
                "Motor2 = " + Motor2 + ", " +
                "Motor3 = " + Motor3 + " " +
            "}";
        }
    }

    /// <summary>
    /// Represents the payload of the HomingBackoff register.
    /// </summary>
    public struct HomingBackoffPayload
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="HomingBackoffPayload"/> structure.
        /// </summary>
        /// <param name="motor0">Backoff of motor 0, in pulses.</param>
        /// <param name="motor1">Backoff of motor 1, in pulses.</param>
        /// <param name="motor2">Backoff of motor 2, in pulses.</param>
        /// <param name="motor3">Backoff of motor 3, in pulses.</param>
        public HomingBackoffPayload(
            ushort motor0,
            ushort motor1,
            ushort motor2,
            ushort motor3)
        {
            Motor0 = motor0;
            Motor1 = motor1;
            Motor2 = motor2;
            Motor3 = motor3;
        }

        /// <summary>
        /// Backoff of motor 0, in pulses.
        /// </summary>
        public ushort Motor0;

        /// <summary>
        /// Backoff of motor 1, in pulses.
        /// </summary>
        public ushort Motor1;

        /// <summary>
        /// Backoff of motor 2, in pulses.
        /// </summary>
        public ushort Motor2;

        /// <summary>
        /// Backoff of motor 3, in pulses.
        /// </summary>
        public ushort Motor3;

        /// <summary>
        /// Returns a <see cref="string"/> that represents the payload of
        /// the HomingBackoff register.
        /// </summary>
        /// <returns>
        /// A <see cref="string"/> that represents the payload of the
        /// HomingBackoff register.
        /// </returns>
        public override string ToString()
        {
            return "HomingBackoffPayload { " +
                "Motor0 = " + Motor0 + ", " +
                "Motor1 = " + Motor1 + ", " +
                "Motor2 = " + Motor2 + ", " +
                "Motor3 = " + Motor3 + " " +
            "}";
        }
    }

    /// <summary>
    /// Specifies the index of each motor.
    /// </summary>
    [Flags]
    public enum StepperMotors : byte
    {
        None = 0x0,
        Motor0 = 0x1,
        Motor1 = 0x2,
        Motor2 = 0x4,
        Motor3 = 0x8
    }

    /// <summary>
    /// Specifies the index of each motor.
    /// </summary>
    [Flags]
    public enum QuadratureEncoders : byte
    {
        None = 0x0,
        Encoder0 = 0x1,
        Encoder1 = 0x2,
        Encoder2 = 0x4
    }

    /// <summary>
    /// Specifies the available digital input lines.
    /// </summary>
    [Flags]
    public enum DigitalInputs : byte
    {
        None = 0x0,
        Input0 = 0x1,
        Input1 = 0x2,
        Input2 = 0x4,
        Input3 = 0x8
    }

    /// <summary>
    /// Specifies the state of the port and digital input line that changed.
    /// </summary>
    [Flags]
    public enum DigitalInputStates : byte
    {
        None = 0x0,
        Input0 = 0x1,
        Input1 = 0x2,
        Input2 = 0x4,
        Input3 = 0x8,
        Input0Changed = 0x10,
        Input1Changed = 0x20,
        Input2Changed = 0x40,
        Input3Changed = 0x80
    }

    /// <summary>
    /// Specifies the type of reading made from the quadrature QuadratureEncoders.
    /// </summary>
    public enum EncoderModeConfig : byte
    {
        Position = 0,
        Displacement = 1
    }

    /// <summary>
    /// Specifies the rate of the events from the quadrature QuadratureEncoders.
    /// </summary>
    public enum EncoderSamplingRateConfig : byte
    {
        Rate100Hz = 0,
        Rate200Hz = 1,
        Rate250Hz = 2,
        Rate500Hz = 3
    }

    /// <summary>
    /// Specifies the motor operation mode.
    /// </summary>
    public enum MotorOperationMode : byte
    {
        QuietMode = 0,
        DynamicMovements = 1
    }

    /// <summary>
    /// Specifies the microstep resolution for each step pulse.
    /// </summary>
    public enum MicrostepResolution : byte
    {
        Microstep8 = 0,
        Microstep16 = 1,
        Microstep32 = 2,
        Microstep64 = 3
    }

    /// <summary>
    /// Specifies the hold current reduction.
    /// </summary>
    public enum HoldCurrentReduction : byte
    {
        ReductionTo50Percent = 0,
        ReductionTo25Percent = 1,
        ReductionTo12Percent = 2,
        NoReduction = 3
    }

    /// <summary>
    /// Specifies the inputs operation mode. Rising and Falling refer to the DigitalInputState bit of the input, which is 1 while the (pulled-up) input line is low: StopMotorOnFalling stops the motor when the line goes high, StopMotorOnRising when it goes low.
    /// </summary>
    public enum InputOpModeConfig : byte
    {
        EventOnly = 0,
        StopMotor0OnRising = 16,
        StopMotor1OnRising = 17,
        StopMotor2OnRising = 18,
        StopMotor3OnRising = 19,
        StopMotor0OnFalling = 32,
        StopMotor1OnFalling = 33,
        StopMotor2OnFalling = 34,
        StopMotor3OnFalling = 35
    }

    /// <summary>
    /// Specifies the input trigger configuration.
    /// </summary>
    public enum TriggerConfig : byte
    {
        FallingEdge = 0,
        RisingEdge = 1
    }

    /// <summary>
    /// Specifies the external connector state that enables the device.
    /// </summary>
    public enum InterlockEnabledConfig : byte
    {
        Closed = 0,
        Open = 1
    }

    /// <summary>
    /// Specifies the rate of the accumulated steps events.
    /// </summary>
    public enum AccumulatedStepsSamplingRateConfig : byte
    {
        Disabled = 0,
        Rate10Hz = 1,
        Rate50Hz = 2,
        Rate100Hz = 3
    }

    /// <summary>
    /// Specifies the current state of the device.
    /// </summary>
    public enum DeviceStateMode : byte
    {
        Disabled = 0,
        Enabled = 1
    }
}
