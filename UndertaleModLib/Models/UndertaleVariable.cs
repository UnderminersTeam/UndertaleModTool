using System;
using Underanalyzer;
using static UndertaleModLib.Models.UndertaleInstruction;

namespace UndertaleModLib.Models;

/// <summary>
/// A variable entry in a GameMaker data file.
/// </summary>
// TODO: INotifyPropertyChanged
public class UndertaleVariable : UndertaleNamedResource, ISearchable, IReferencedObject, IDisposable, IGMVariable
{
    /// The name of the Variable.
    public UndertaleString Name { get; set; }

    /// <summary>
    /// The type of the variable.
    /// </summary>
    public InstanceType InstanceType { get; set; }

    /// <summary>
    /// TODO: some id?
    /// </summary>
    public int VarID { get; set; }

    /// <inheritdoc />
    public uint Occurrences { get; set; }

    /// <inheritdoc />
    public UndertaleInstruction FirstAddress { get; set; }

    /// <inheritdoc />
    public int NameStringID { get; set; }

    /// <summary>
    /// OBSOLETE. This variable is now located at <see cref="NameStringID"/>.
    /// </summary>
    [Obsolete("This variable has been renamed to NameStringID.")]
    public int UnknownChainEndingValue { get => NameStringID; set => NameStringID = value; }


    /// <inheritdoc />
    public void Serialize(UndertaleWriter writer)
    {
        writer.WriteUndertaleString(Name);
        if (writer.undertaleData.GeneralInfo?.BytecodeVersion >= 15)
        {
            writer.Write((int)InstanceType);
            writer.Write(VarID);
        }
        writer.Write(Occurrences);
        if (Occurrences > 0)
            writer.Write(writer.GetAddressForUndertaleObject(FirstAddress));
        else
            writer.Write(-1);
    }

    /// <inheritdoc />
    public void Unserialize(UndertaleReader reader)
    {
        Name = reader.ReadUndertaleString();
        if (reader.undertaleData.GeneralInfo?.BytecodeVersion >= 15)
        {
            InstanceType = (InstanceType)reader.ReadInt32();
            VarID = reader.ReadInt32();
        }
        Occurrences = reader.ReadUInt32();
        if (Occurrences > 0)
        {
            FirstAddress = reader.ReadUndertaleObjectPointer<UndertaleInstruction>();
            ParseReferenceChain(reader, this);
        }
        else
        {
            if (reader.ReadInt32() != -1)
                throw new Exception("Variable with no occurrences, but still has a first occurrence address");
            FirstAddress = null;
        }
    }

    /// <summary>
    /// Calculates the stored instance type for a variable entry (i.e., <see cref="UndertaleVariable"/> itself).
    /// </summary>
    public static InstanceType CalculateInstType(InstanceType inst, bool isBuiltin, UndertaleData data)
    {
        // Local variables are defined distinctly
        if (inst == InstanceType.Local)
        {
            throw new InvalidOperationException("Use IList<UndertaleVariable>.DefineLocal instead");
        }

        // Handle builtin variables always using "self"
        if (isBuiltin)
        {
            inst = InstanceType.Self;
        }

        // Handle bytecode 14 differences
        if (data.GeneralInfo.BytecodeVersion <= 14)
        {
            // In bytecode 14, instance types are always undefined for some reason
            inst = InstanceType.Undefined;
        }

        return inst;
    }

    /// <inheritdoc />
    public override string ToString()
    {
        return Name?.Content != null ? Name.Content : "<NULL_VAR_NAME>";
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        GC.SuppressFinalize(this);

        Name = null;
        FirstAddress = null;
    }

    /// <inheritdoc />
    public bool SearchMatches(string filter)
    {
        return Name?.SearchMatches(filter) ?? false;
    }

    // Underanalyzer implementations
    IGMString IGMVariable.Name => Name;
    IGMInstruction.InstanceType IGMVariable.InstanceType => (IGMInstruction.InstanceType)InstanceType;
    int IGMVariable.VariableID => VarID;
}
