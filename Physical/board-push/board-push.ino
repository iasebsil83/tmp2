/*
========> board-push.ino BASED ON:
  Project: 01_MQTT_Client_Button
  Author: Luis Quintero
  Date: 2025-10-03
  Board: ESP32-S2 (Adapt Pin Layout for ESP32 or ESP32-S3)
  Description:
    Basic sketch demonstrating a button inputs with MQTT. 
    
    Behavior:
    - The built-in button sends a message to MQTT broker.
    
    All communication goes through MQTT Messages. Note that
    the WiFi and MQTT values default to the credentials
    required to connect with the MQTT Broker at Extrality Lab.
*/



// ---------------- EXT ----------------

//nwk
#include <WiFi.h>
#include <PubSubClient.h>






// ---------------- CFG ----------------

//wifi: auth
const char* WIFI_SSID                   = "IAS20"; //"dsv-extrality-lab";
const char* WIFI_PASSWORD               = "Seboulette"; //"expiring-unstuck-slider";
const int   WIFI_CONNECTION_RETRY_DELAY = 1000; //in ms

//mqtt: broker auth
const char* MQTT_BROKER   = "test.mosquitto.org"; //"inf-liva-server-eth.dsv.local.su.se";
const int   MQTT_PORT     = 1883;
const char* MQTT_USERNAME = ""; //"esp32";
const char* MQTT_PASSWORD = ""; //"extrality";

//mqtt: settings
const int MQTT_CONNECTION_RETRY_DELAY = 2000; //in ms

//serial
const int SERIAL_FREQ                   = 115200;
const int SERIAL_AFTER_CONNECTION_DELAY = 100; //in ms
const int SERIAL_CHECK_THRESHOLD        = 5000; //in ms <<<<<<<<<<<<<<<<<<<< ?

//btn
const int BTN__PIN = 10; //0;
const int BTN__INACCESSIBLE_DELAY = 200; //in ms

//led
const int LED_R__PIN = 1; //13;
const int LED_G__PIN = 2;
const int LED_B__PIN = 3;






// ---------------- TYPES ----------------

//mqtt info
struct MqttClient {
  PubSubClient psClient;
  String       id;
  const char*  username;
  const char*  password;
};






// ---------------- DEFS ----------------

//wifi
WiFiClient espClient;

//mqtt channels
MqttClient unityLnk = {
  PubSubClient(espClient),
  "",
  MQTT_USERNAME,
  MQTT_PASSWORD
};

//btn state
bool btnState;
bool btnState_last = HIGH;

//mqtt: topics
char topic_btnState[50] = "/btnState";

//mqtt: subscribers
char topic_ledState[50] = "/ledState";






// ---------------- GNC TOOLS ----------------

//nwk
String getMacAddress() {

  //ESP32 MAC address
  String macStr = String(WiFi.macAddress()); //format "AA:BB:CC:DD:EE:FF"
  Serial.print("Full MAC address:");
  Serial.println(macStr);

  //optional: Remove colons if you want a clean topic name
  macStr.replace(":", "");
  String macStr4 = macStr.substring(macStr.length() - 4);
  macStr4.toLowerCase();

  //dbg
  Serial.print("Device ID (Last four characters): ");
  Serial.println(macStr4);
  return macStr4;
}

bool ensureMqtt(MqttClient& client) {

  //already connected => skip
  if (client.psClient.connected()) return true;

  //as long as we are not connected
  while (!client.psClient.connected()) {
    Serial.printf("Connecting %s to MQTT broker %s\n", client.id.c_str(), client.username);

    //attempt connection
    bool isConnected = client.psClient.connect(client.id.c_str(), client.username, client.password);

    //success => end here
    if (isConnected) {
      Serial.println("MQTT broker connected");
      return true;
    }

    //failed => retry
    else {
      Serial.print("Failed with state ");
      Serial.print(client.psClient.state());
      delay(MQTT_CONNECTION_RETRY_DELAY);
    }
  }
}

//prototype for further impl
void mqttCallback(char *subscriber, byte *payload, unsigned int length);






// ---------------- EXE ----------------

//ini
void setup() {

  //serial start
  Serial.begin(SERIAL_FREQ);
  while (!Serial && millis() < SERIAL_CHECK_THRESHOLD);
  delay(SERIAL_AFTER_CONNECTION_DELAY);

  //btn
  pinMode(BTN__PIN, INPUT_PULLUP);

  //led
  pinMode(LED_R__PIN, OUTPUT);
  pinMode(LED_G__PIN, OUTPUT);
  pinMode(LED_B__PIN, OUTPUT);
  digitalWrite(LED_R__PIN, LOW);
  digitalWrite(LED_G__PIN, LOW);
  digitalWrite(LED_B__PIN, LOW);

  //WiFi connect
  WiFi.begin(WIFI_SSID, WIFI_PASSWORD);
  while (WiFi.status() != WL_CONNECTED) {
    delay(WIFI_CONNECTION_RETRY_DELAY);
    Serial.println("Connecting to WiFi..");
  }
  Serial.println("Connected to the Wi-Fi network");

  //MQTT connect
  unityLnk.psClient.setServer(MQTT_BROKER, MQTT_PORT);
  unityLnk.psClient.setCallback(mqttCallback);

  //get MAC adr (used to make a custom client ID)
  String deviceMacID = getMacAddress();
  unityLnk.id = "esp32-client-" + deviceMacID;
  ensureMqtt(unityLnk);

  //build the topics strings, preceding the client id
  Serial.println("\t[[MQTT Published Topics]]");
  String topic_btnState_full = "PIEX/" + deviceMacID + topic_btnState;
  topic_btnState_full.toCharArray(topic_btnState, sizeof(topic_btnState));
  Serial.println(topic_btnState);

  //subscribe to topics
  Serial.println("\t[[MQTT Subscribed Topics]]");
  String topic_ledState_full = "PIEX/" + deviceMacID + topic_ledState;
  topic_ledState_full.toCharArray(topic_ledState, sizeof(topic_ledState));
  unityLnk.psClient.subscribe(topic_ledState);
}

//run
void loop() {

  //ensure connections
  ensureMqtt(unityLnk);
  unityLnk.psClient.loop();

  //btn status change => publish on topic
  btnState = digitalRead(BTN__PIN);
  if (btnState != btnState_last) {
    String btnState_str = String(btnState);

    //publish cur btn status
    unityLnk.psClient.publish(topic_btnState, btnState_str.c_str());
    Serial.println("Button status changed: " + btnState_str);

    //update last status
    btnState_last = btnState;

    //small idle to debounce
    delay(BTN__INACCESSIBLE_DELAY);
  }
}



//mqtt subscriptions callback
void mqttCallback(char* subscriber, byte* payload, unsigned int length) {

  //dbg
  Serial.print("Message arrived in Subscriber: ");
  Serial.println(subscriber);
  Serial.print("Message:");

  //print msg
  String message;
  for (int i = 0; i < length; i++) {
    Serial.println((char)payload[i]);
    message += (char)payload[i];
  }

  //react to msg
  bool ledState = message[1] - '0';
  switch (message[0]){
    case 'R': Serial.printf("red %i", ledState); digitalWrite(LED_R__PIN, ledState); break;
    case 'G': Serial.printf("green %i", ledState); digitalWrite(LED_G__PIN, ledState); break;
    case 'B': Serial.printf("blue %i", ledState); digitalWrite(LED_B__PIN, ledState); break;
  }
}
