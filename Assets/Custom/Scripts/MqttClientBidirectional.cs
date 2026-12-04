using System.Collections.Generic;
using M2MqttUnity;
using uPLibrary.Networking.M2Mqtt.Messages;
using UnityEngine;



public class MqttClientBidirectional : M2MqttUnityClient {

    //topics
    //[Header("Topics Config")]
    private string topic_publish   = "PIEX/bf34/ledState";
    private string topic_subscribe = "PIEX/bf34/btnState";

    //msgs
    private List<string> eventMsg = new List<string>();



    //ini
    protected override void Start() {
        base.Start();
        MqttCfg.setDefaults(this as M2MqttUnityClient);
    }



    //run
    protected override void Update() {
        base.Update();

        if (eventMsg.Count > 0) {
            foreach (string msg in eventMsg) { ProcessMessage(msg); }
            eventMsg.Clear();
        }
    }



    //events
    protected override void OnConnecting() {
        base.OnConnecting();
        Debug.Log($"MQTT: {topic_publish} connecting to broker on " + brokerAddress + ":" + brokerPort.ToString() + "...\n");
    }

    protected override void OnConnected() {
        base.OnConnected();
        Debug.Log($"MQTT: {topic_publish} connected!");
        PublishInitialTopic();
    }

    protected override void SubscribeTopics() {
        client.Subscribe(new string[] { topic_subscribe }, new byte[] { MqttMsgBase.QOS_LEVEL_EXACTLY_ONCE });
    }

    protected override void UnsubscribeTopics() {
        client.Unsubscribe(new string[] { topic_subscribe });
    }

    protected override void DecodeMessage(string topic, byte[] message) {
        string msg = System.Text.Encoding.UTF8.GetString(message);
        Debug.Log("Received: " + msg);
        StoreMessage(msg);

        if (topic_subscribe == topic) {
            Debug.Log($"Topic matches: {topic}! Do something with message: {message} ");

            //push ball
            if(msg == "1"){
                GameObject player    = GameObject.Find("player");
                GameObject pushPanel = GameObject.Find("world/player_push-panel/canvas/content/bg");
                Vector3 moveDir      = (player.transform.position - pushPanel.transform.position).normalized;
                player.GetComponent<Rigidbody>().AddForce(moveDir * 10f, ForceMode.Impulse);
            }
        }
    }

    private void StoreMessage(string msg) {
        eventMsg.Add(msg);
    }

    private void ProcessMessage(string msg) {
        Debug.Log("Received: " + msg);
    }

    private void OnDestroy() {
        Disconnect();
    }



    //buttons callbacks
    public void PublishInitialTopic() {
        /*client.Publish(
            topic_publish,
            System.Text.Encoding.UTF8.GetBytes("Connected from Unity..."),
            MqttMsgBase.QOS_LEVEL_EXACTLY_ONCE,
            false
        );

        Debug.Log($"Topic {topic_publish} published");*/
    }

    public void PublishTopicValue(string msg) {
        client.Publish(
            topic_publish,
            System.Text.Encoding.UTF8.GetBytes(msg),
            MqttMsgBase.QOS_LEVEL_EXACTLY_ONCE,
            false
        );
    }

    public void SubscribeToTopic() {
        SubscribeTopics();
    }

    public void UnsubscribeFromTopic() {
        UnsubscribeTopics();
    }
}
