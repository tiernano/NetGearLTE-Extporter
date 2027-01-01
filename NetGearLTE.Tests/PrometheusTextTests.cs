using NetGearLTE.Library;

namespace NetGearLTE.Tests;

public class PrometheusTextTests
{
    [Fact]
    public void WritesValuesAndLeavesOutMissingOnes()
    {
        var text = PrometheusText.Format(Model.Parse("""
            {"wwan":{"dataTransferredTx":"100","dataUsage":{"generic":{"dataTransferred":5000000000}},
              "signalStrength":{"rsrp":-113}}}
            """));

        Assert.Contains("# TYPE netgear_lte_transmit_bytes_total counter\nnetgear_lte_transmit_bytes_total 100\n", text);
        Assert.Contains("\nnetgear_lte_billing_cycle_used_bytes 5000000000\n", text);
        Assert.Contains("\nnetgear_lte_signal_rsrp_dbm -113\n", text);
        Assert.Contains("\nnetgear_lte_up 1\n", text);
        Assert.DoesNotContain("sinr", text);
    }

    [Fact]
    public void ReportsOnlyDownWhenTheModemCannotBeRead()
    {
        var text = PrometheusText.Format(null);

        Assert.EndsWith("\nnetgear_lte_up 0\n", text);
        Assert.Equal(3, text.Split('\n', StringSplitOptions.RemoveEmptyEntries).Length);
    }
}
