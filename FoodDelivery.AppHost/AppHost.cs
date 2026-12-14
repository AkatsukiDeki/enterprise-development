var builder = DistributedApplication.CreateBuilder(args);

var batchSize = builder.AddParameter("GeneratorBatchSize");
var payloadLimit = builder.AddParameter("GeneratorPayloadLimit");
var waitTime = builder.AddParameter("GeneratorWaitTime");
var kafkaTopic = builder.AddParameter("KafkaTopic");
var kafkaConsumerGroup = builder.AddParameter("KafkaConsumerGroup");

var sqlServer = builder.AddSqlServer("sqlserver")
    .AddDatabase("FoodDeliveryDb");

var kafka = builder.AddKafka("fooddelivery-kafka")
    .WithKafkaUI();

var api = builder.AddProject<Projects.FoodDelivery_Api>("api")
    .WithEnvironment("BusType", "Kafka")
    .WithEnvironment("Kafka__TopicName", kafkaTopic)
    .WithEnvironment("Kafka__ConsumerGroup", kafkaConsumerGroup)
    .WithReference(sqlServer)
    .WaitFor(sqlServer)
    .WithReference(kafka)
    .WaitFor(kafka);

builder.AddProject<Projects.FoodDelivery_Generator_Kafka>("generator-kafka")
    .WithEnvironment("Generator__BatchSize", batchSize)
    .WithEnvironment("Generator__PayloadLimit", payloadLimit)
    .WithEnvironment("Generator__WaitTime", waitTime)
    .WithEnvironment("Kafka__TopicName", kafkaTopic)
    .WithReference(kafka)
    .WaitFor(kafka)
    .WaitFor(api);

builder.Build().Run();
