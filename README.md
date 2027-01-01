# NetGear LTE exporter

A [Prometheus](https://prometheus.io) exporter for Netgear LTE modems. It reads the modem's own API each time
Prometheus scrapes it. Written for the LB2120, and handles the LM1200's data layout too.

To send the same data to InfluxDB instead, use [NetGearLTE-InfluxDB](https://github.com/tiernano/NetGearLTE-InfluxDB).

## Run it

```yaml
services:
  netgear-lte-exporter:
    image: ghcr.io/tiernano/netgearlte-extporter:main
    restart: unless-stopped
    ports:
      - "8080:8080"
    environment:
      Settings__netgear__url: http://192.168.5.1
      Settings__netgear__password: ${NETGEAR_PASSWORD:?}
```

Then add it to Prometheus:

```yaml
scrape_configs:
  - job_name: netgear-lte
    static_configs:
      - targets: ["netgear-lte-exporter:8080"]
```

## Metrics

All names start with `netgear_lte_`. A value the modem does not report is left out.

| Metric | Meaning |
|---|---|
| `up` | 1 if the modem could be read, 0 if not |
| `transmit_bytes_total`, `receive_bytes_total` | Traffic, as counted by the modem |
| `billing_cycle_used_bytes`, `billing_cycle_limit_bytes` | Data used and the limit for this billing cycle |
| `billing_cycle_remainder` | The modem's `billingCycleRemainder` value, unchanged |
| `signal_rsrp_dbm`, `signal_rsrq_db`, `signal_sinr_db`, `signal_rssi_dbm` | LTE signal |
| `signal_rscp_dbm`, `signal_ecio_db` | 3G signal |
| `signal_bars`, `radio_quality` | The modem's own signal ratings |
| `sms_messages`, `sms_unread_messages` | SMS stored on the modem |

Alert on `netgear_lte_up == 0` to hear when the modem can't be read.
