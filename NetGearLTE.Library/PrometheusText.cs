using System.Globalization;
using System.Text;

namespace NetGearLTE.Library
{
    /// <summary>Writes the modem's values in the Prometheus text format.</summary>
    public static class PrometheusText
    {
        /// <param name="model">The modem's values, or null if it could not be read.</param>
        public static string Format(Model model)
        {
            var text = new StringBuilder();

            void Add(string name, string type, string help, long? value)
            {
                // A value the modem did not report is left out, so it never looks like a real zero.
                if (value == null)
                {
                    return;
                }

                text.Append($"# HELP netgear_lte_{name} {help}\n# TYPE netgear_lte_{name} {type}\n");
                text.Append($"netgear_lte_{name} {value.Value.ToString(CultureInfo.InvariantCulture)}\n");
            }

            Add("up", "gauge", "1 if the modem could be read, 0 if not.", model == null ? 0 : 1);
            if (model == null)
            {
                return text.ToString();
            }

            Add("transmit_bytes_total", "counter", "Bytes sent, as counted by the modem.", model.Tx);
            Add("receive_bytes_total", "counter", "Bytes received, as counted by the modem.", model.Rx);
            Add("billing_cycle_used_bytes", "gauge", "Data used in this billing cycle.", model.DataTransferred);
            Add("billing_cycle_limit_bytes", "gauge", "Data limit for the billing cycle, 0 if not set.", model.BillingCycleLimit);
            Add("billing_cycle_remainder", "gauge", "The modem's billingCycleRemainder value, unchanged.", model.BillingCycleRemainder);
            Add("signal_rssi_dbm", "gauge", "Received signal strength (RSSI).", model.Rssi);
            Add("signal_rscp_dbm", "gauge", "3G received signal code power (RSCP).", model.Rscp);
            Add("signal_ecio_db", "gauge", "3G signal quality (Ec/Io).", model.Ecio);
            Add("signal_rsrp_dbm", "gauge", "LTE received signal power (RSRP).", model.Rsrp);
            Add("signal_rsrq_db", "gauge", "LTE received signal quality (RSRQ).", model.Rsrq);
            Add("signal_sinr_db", "gauge", "Signal to noise ratio (SINR).", model.Sinr);
            Add("signal_bars", "gauge", "Signal bars shown by the modem.", model.Bars);
            Add("radio_quality", "gauge", "The modem's own radio quality score.", model.Quality);
            Add("sms_messages", "gauge", "SMS messages stored on the modem.", model.SmsCount);
            Add("sms_unread_messages", "gauge", "Unread SMS messages.", model.SmsUnread);
            return text.ToString();
        }
    }
}
