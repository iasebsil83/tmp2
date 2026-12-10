using System;
using System.Collections.Generic;
using M2MqttUnity;
using uPLibrary.Networking.M2Mqtt.Messages;
using UnityEngine;
using static Generic;



public class MqttClientBidirectional : M2MqttUnityClient {

    //defs
    private const byte EVENT__SELECT_BTN = 0x00;
    private const byte EVENT__SCROLL     = 0x01;
    private const byte EVENT__FLEX       = 0x02;
    private const byte EVENT__MENU_BTN   = 0x03;

    //topics: btn state
    //private string topic_publish = "PIEX//ledState";
    private string topic_handEvents = "PIEX/bf34/handEvents";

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

        //msg received => process it/them
        if (eventMsg.Count > 0) {
            foreach (string msg in eventMsg) { ProcessMessage(msg); }
            eventMsg.Clear();
        }
    }



    //events
    protected override void OnConnecting() {
        base.OnConnecting();
        //Debug.Log($"MQTT: {topic_publish} connecting to broker on " + brokerAddress + ":" + brokerPort.ToString() + "...\n");
    }

    protected override void OnConnected() {
        base.OnConnected();
        //Debug.Log($"MQTT: {topic_publish} connected!");
        //PublishInitialTopic();
    }

    protected override void SubscribeTopics() {
        client.Subscribe(new string[] { topic_handEvents }, new byte[] { MqttMsgBase.QOS_LEVEL_EXACTLY_ONCE });
    }

    protected override void UnsubscribeTopics() {
        client.Unsubscribe(new string[] { topic_handEvents });
    }

    protected override void DecodeMessage(string topic, byte[] message) {
        string msg = System.Text.Encoding.UTF8.GetString(message);
        Debug.Log("Received: " + msg);
        StoreMessage(msg);



        //hand events
        if(topic == topic_handEvents) {
            Debug.Log($"Topic matches: {topic}! Do something with message: {message} ");

            //msg stc: hand-id (2 bytes), sensor-id (1 byte), state (1 byte)
            int nbrMsg = Convert.ToInt32(msg);

            //decode msg
            byte  value     = (byte)  ( nbrMsg & 0x0000_00ff         );
            byte  sensorID  = (byte)  ((nbrMsg & 0x0000_ff00) >> 0x10);
            short tgtHandID = (short) ((nbrMsg & 0xffff_0000) >> 0x18);
            Debug.Log("Received hand event via nwk, ID:" + tgtHandID);

            //get tgted hand
            HandEvents tgt = getHandEventsFromID(tgtHandID);
            if(tgt is null) { Debug.Log("Ignoring hand event \"" + msg + "\", no hand could be found with ID: " + tgtHandID); return; }
            Debug.Log("Found a hand matching event!");

            //redirect callback
            switch(sensorID) {

                //select btn
                case EVENT__SELECT_BTN:
                    if(value == 0) { tgt.SelectEntered(); }
                    else           { tgt.SelectExited();  }
                break;

                //scroll (linear pos sensor)
                case EVENT__SCROLL: tgt.Scrolled(value); break;

                //flex sensor
                case EVENT__FLEX: tgt.FlexionUpdated(value);  break;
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
    /*public void PublishInitialTopic() {
        /*client.Publish(
            topic_publish,
            System.Text.Encoding.UTF8.GetBytes("Connected from Unity..."),
            MqttMsgBase.QOS_LEVEL_EXACTLY_ONCE,
            false
        );

        Debug.Log($"Topic {topic_publish} published");
    }*/

    /*public void PublishTopicValue(string msg) {
        client.Publish(
            topic_publish,
            System.Text.Encoding.UTF8.GetBytes(msg),
            MqttMsgBase.QOS_LEVEL_EXACTLY_ONCE,
            false
        );
    }*/

    public void SubscribeToTopic() {
        SubscribeTopics();
    }

    public void UnsubscribeFromTopic() {
        UnsubscribeTopics();
    }
}
