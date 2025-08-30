
import 'package:janari0/model/user.dart';
import 'package:janari0/utils/challenge_status.dart';
import 'package:json_annotation/json_annotation.dart';

part 'user_challenge14072025.g.dart';

@JsonSerializable(explicitToJson: true)
class UserChallenge14072025 {
  int? userChallenge14072025Id = 1;
  int? userId;
  User? user;
  DateTime? acceptanceDate;
  int? status;
  int? numberOfCompletedTasks;
  DateTime? finishedDate;
  UserChallenge14072025(
      {this.userChallenge14072025Id,
      this.userId,
      this.acceptanceDate,
      this.status,
      this.numberOfCompletedTasks,
      this.finishedDate});

  factory UserChallenge14072025.fromJson(Map<String, dynamic> json) =>
      _$UserChallenge14072025FromJson(json);

  /// Connect the generated [_$UserChallenge14072025ToJson] function to the `toJson` method.
  Map<String, dynamic> toJson() => _$UserChallenge14072025ToJson(this);
}
