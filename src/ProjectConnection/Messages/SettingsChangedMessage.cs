using ProjectConnection.Storage.Models;

namespace ProjectConnection.Messages;

public sealed record SettingsChangedMessage(Profile Profile);
