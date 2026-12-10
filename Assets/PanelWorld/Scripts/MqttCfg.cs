using UnityEngine;
using uPLibrary.Networking.M2Mqtt;
using M2MqttUnity;

public class MqttCfg : MonoBehaviour {

    //cfg: auth
    public const string BROKER_ADDRESS = "test.mosquitto.org"; //"inf-liva-server-eth.dsv.local.su.se";
    public const int    BROKER_PORT    = 1883;
    public const bool   IS_ENCRYPTED   = false;

    //cfg: connection params
    public const int    CONNECTION_DELAY      = 500;
    public const int    TIMEOUT_ON_CONNECTION = MqttSettings.MQTT_CONNECT_TIMEOUT;
    public const bool   AUTO_CONNECT          = true;
    public const string MQTT_USER_NAME        = ""; //"esp32";
    public const string MQTT_PASSWORD         = ""; //"extrality";

    public static void setDefaults(M2MqttUnityClient tgt) {

        //cfg: auth
        tgt.brokerAddress = MqttCfg.BROKER_ADDRESS;
        tgt.brokerPort    = MqttCfg.BROKER_PORT;
        tgt.isEncrypted   = MqttCfg.IS_ENCRYPTED;

        //cfg: connection params
        tgt.connectionDelay     = MqttCfg.CONNECTION_DELAY;
        tgt.timeoutOnConnection = MqttCfg.TIMEOUT_ON_CONNECTION;
        tgt.autoConnect         = MqttCfg.AUTO_CONNECT;
        tgt.mqttUserName        = MqttCfg.MQTT_USER_NAME;
        tgt.mqttPassword        = MqttCfg.MQTT_PASSWORD;
    }
}
