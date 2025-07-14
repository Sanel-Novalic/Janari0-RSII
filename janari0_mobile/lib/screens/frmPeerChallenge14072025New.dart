
import 'package:firebase_auth/firebase_auth.dart';
import 'package:flutter/material.dart';
import 'package:janari0/model/user_challenge14072025.dart';
import 'package:janari0/providers/user_challenge14072025_provider.dart';
import 'package:janari0/model/user.dart' as u;
import 'package:janari0/providers/user_provider.dart';

class FrmPeerChallenge14072025New extends StatefulWidget {
  const FrmPeerChallenge14072025New({super.key});
  @override
  State<StatefulWidget> createState() => _FrmPeerChallenge14072025New();
}

class _FrmPeerChallenge14072025New extends State<FrmPeerChallenge14072025New> {
  UserChallenge14072025Provider userChallenge14072025Provider = UserChallenge14072025Provider();
  UserProvider userProvider = UserProvider();
  List<UserChallenge14072025> userChallenge14072025List = [];
  List<u.User> userList = [];
  @override
  void initState() {
    super.initState();
    userProvider.get().then((value) {
      setState(() {
        userList = value;
      });
    });
    userChallenge14072025Provider.get().then((value) {
      setState(() {
        userChallenge14072025List = value;
      });
    });
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: const Text('FrmChallenges14072025'),
      ),
      body: Column(
        children: [
          DropdownMenu(
            dropdownMenuEntries: userList.map((e) => DropdownMenuEntry(value: e.userId, label: e.username)).toList(),
            onSelected: (value) {
              print(value);
            },
          ),
        ],
      ),
    );  
  }
}
