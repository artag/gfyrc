using FluentAssertions;
using FluentAssertions.Execution;
using GfyRC.Application;
using GfyRC.Interfaces.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace GfyRC.Unit.Tests;

/// <summary>
/// Tests for <see cref="ITlsHandshake"/>.
/// </summary>
public class TlsHandshakeTests : IDisposable
{
    private readonly Mock<IRandomGenerator> _generator;
    private readonly ServiceProvider _serviceProvider;
    private readonly ITlsHandshake _sut;

    /// <summary>
    /// Initializes a new instance of the <see cref="TlsHandshakeTests"/> class.
    /// </summary>
    public TlsHandshakeTests()
    {
        _generator = new Mock<IRandomGenerator>();
        _serviceProvider = ServiceProviderUnderTest
            .Create((typeof(IRandomGenerator), _generator.Object));
        _sut = _serviceProvider.GetRequiredService<ITlsHandshake>();
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _serviceProvider?.Dispose();
    }

#pragma warning disable CA1812 // Avoid uninstantiated internal classes
#pragma warning disable CA1861 // Avoid constant arrays as arguments

    private sealed class FragmentInitialTlsDataTestCases
        : TheoryData<byte[], byte[], int[]>
    {
        public FragmentInitialTlsDataTestCases()
        {
            Add(
                File.ReadAllBytes(@"TestData/784844488500_in.bin"),
                File.ReadAllBytes(@"TestData/784844488500_out.bin"),
                new[] { 120, 163, 52, 75, 99, 1, });
            Add(
                File.ReadAllBytes(@"TestData/785000040100_in.bin"),
                File.ReadAllBytes(@"TestData/785000040100_out.bin"),
                new[] { 310, 193, 1, 3, 3, });
            Add(
                File.ReadAllBytes(@"TestData/785356939300_in.bin"),
                File.ReadAllBytes(@"TestData/785356939300_out.bin"),
                new[] { 251, 38, 208, 3, 5, 3, 2, });
            Add(
                File.ReadAllBytes(@"TestData/787441219400_in.bin"),
                File.ReadAllBytes(@"TestData/787441219400_out.bin"),
                new[] { 789, 682, 233, 11, 53, 42, 2, 14, 4, 1, 1, });
            Add(
                File.ReadAllBytes(@"TestData/787444232100_in.bin"),
                File.ReadAllBytes(@"TestData/787444232100_out.bin"),
                new[] { 598, 580, 551, 16, 12, 58, 6, 5, 4, 1, 1, });
            Add(
                File.ReadAllBytes(@"TestData/788600126000_in.bin"),
                File.ReadAllBytes(@"TestData/788600126000_out.bin"),
                new[] { 175, 98, 234, 2, 1, });
            Add(
                File.ReadAllBytes(@"TestData/788722809600_in.bin"),
                File.ReadAllBytes(@"TestData/788722809600_out.bin"),
                new[] { 644, 1024, 113, 18, 16, 4, 4, 6, 2, 1, });
            Add(
                File.ReadAllBytes(@"TestData/788750410300_in.bin"),
                File.ReadAllBytes(@"TestData/788750410300_out.bin"),
                new[] { 795, 157, 464, 175, 224, 7, 9, 1 });
            Add(
                File.ReadAllBytes(@"TestData/789353890000_in.bin"),
                File.ReadAllBytes(@"TestData/789353890000_out.bin"),
                new[] { 1718, 54, 25, 1, 2 });
            Add(
                File.ReadAllBytes(@"TestData/789401886400_in.bin"),
                File.ReadAllBytes(@"TestData/789401886400_out.bin"),
                new[] { 1144, 273, 231, 162, 7, 8, 7 });
            Add(
                File.ReadAllBytes(@"TestData/793238364500_in.bin"),
                File.ReadAllBytes(@"TestData/793238364500_out.bin"),
                new[] { 120, 74, 176, 3, 112, 23, 1, 1 });
            Add(
                File.ReadAllBytes(@"TestData/803167569800_in.bin"),
                File.ReadAllBytes(@"TestData/803167569800_out.bin"),
                new[] { 1072, 164, 114, 110, 73, 81, 61, 38, 15, 3, 8, });
            Add(
                File.ReadAllBytes(@"TestData/803613681300_in.bin"),
                File.ReadAllBytes(@"TestData/803613681300_out.bin"),
                new[] { 1679, 32, 24, 1, });
        }
    }

#pragma warning restore CA1812 // Avoid uninstantiated internal classes
#pragma warning restore CA1861 // Avoid constant arrays as arguments

    /// <summary>
    /// Test data fragmentation before handshake.
    /// </summary>
    [Theory]
    [ClassData(typeof(FragmentInitialTlsDataTestCases))]
    public void Fragment_binary_input_data(
        byte[] inputData, byte[] expected, int[] chunksLength)
    {
        // Arrange
        var g = _generator.SetupSequence(
            g => g.GetRandomInt(It.IsAny<int>(), It.IsAny<int>()));

        chunksLength.Should().NotBeNull();
        foreach (var chunkLength in chunksLength)
        {
            g = g.Returns(chunkLength);
        }

        g.Throws(new AssertionFailedException("Test failed"));

        // Act
        var actual = _sut.FragmentData(inputData);

        // Assert
        actual.Should().BeEquivalentTo(expected);
    }
}
