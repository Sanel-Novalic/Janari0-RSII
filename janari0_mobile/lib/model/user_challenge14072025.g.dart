// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'user_challenge14072025.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

UserChallenge14072025 _$UserChallenge14072025FromJson(
        Map<String, dynamic> json) =>
    UserChallenge14072025(
      userChallenge14072025Id: json['userChallenge14072025Id'] as int?,
      userId: json['userId'] as int?,
      acceptanceDate: json['acceptanceDate'] == null
          ? null
          : DateTime.parse(json['acceptanceDate'] as String),
      status: json['status'] as int?,
      numberOfCompletedTasks: json['numberOfCompletedTasks'] as int?,
      finishedDate: json['finishedDate'] == null
          ? null
          : DateTime.parse(json['finishedDate'] as String),
    )..user = json['user'] == null
        ? null
        : User.fromJson(json['user'] as Map<String, dynamic>);

Map<String, dynamic> _$UserChallenge14072025ToJson(
        UserChallenge14072025 instance) =>
    <String, dynamic>{
      'userChallenge14072025Id': instance.userChallenge14072025Id,
      'userId': instance.userId,
      'user': instance.user?.toJson(),
      'acceptanceDate': instance.acceptanceDate?.toIso8601String(),
      'status': instance.status,
      'numberOfCompletedTasks': instance.numberOfCompletedTasks,
      'finishedDate': instance.finishedDate?.toIso8601String(),
    };
