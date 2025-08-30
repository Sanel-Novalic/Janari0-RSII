
import 'package:firebase_auth/firebase_auth.dart';
import 'package:flutter/material.dart';
import 'package:janari0/model/user_challenge14072025.dart';
import 'package:janari0/providers/user_challenge14072025_provider.dart';
import 'package:janari0/model/user.dart' as u;
import 'package:janari0/screens/frmPeerChallenge14072025New.dart';

class FrmChallenges14072025 extends StatefulWidget {
  const FrmChallenges14072025({super.key});
  @override
  State<StatefulWidget> createState() => _FrmChallenges14072025();
}

class _FrmChallenges14072025 extends State<FrmChallenges14072025> {
  UserChallenge14072025Provider userChallenge14072025Provider = UserChallenge14072025Provider();
  List<UserChallenge14072025> userChallenge14072025List = [];

  List<String> statusList = ["accepted", "in progress", "finished", "canceled"];
  @override
  void initState() {
    super.initState();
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
        actions: [ 
          IconButton(onPressed: () {
            Navigator.push(context, MaterialPageRoute(builder: (context) => FrmPeerChallenge14072025New()));
          }, icon: Icon(Icons.add))
        ],
      ),
      body: Column(
        children: [
          Text("s"),
          ListView.builder(
                                  itemCount: 1,
                                  scrollDirection: Axis.vertical,
                                  shrinkWrap: true,
                                  itemBuilder: (BuildContext context, int i) =>
                                      Padding(
                                    padding: const EdgeInsets.all(8.0),
                                    child: Row(children: [
                                      Padding(padding: const EdgeInsets.all(1.0), child: Text('Username'),),
                                      Padding(padding: const EdgeInsets.all(2.0), child: Text('Acc date'),),
                                      Padding(padding: const EdgeInsets.all(2.0), child: Text('Status'),),
                                      Padding(padding: const EdgeInsets.all(2.0), child: Text('No of done tasks'),),
                                      Padding(padding: const EdgeInsets.all(2.0), child: Text('Fin date'),),
                                    ],)
                                  ),  
                                ),
          ListView.builder(
                                  itemCount: userChallenge14072025List.length,
                                  scrollDirection: Axis.vertical,
                                  shrinkWrap: true,
                                  itemBuilder: (BuildContext context, int i) =>
                                      Padding(
                                    padding: const EdgeInsets.all(8.0),
                                    child: Row(children: [
                                      Padding(padding: const EdgeInsets.all(2.0), child: Text(userChallenge14072025List[i].user?.username ?? ''),),
                                      Padding(padding: const EdgeInsets.all(2.0), child: Text(userChallenge14072025List[i].acceptanceDate?.toString() ?? ''),),
                                      Padding(padding: const EdgeInsets.all(2.0), child: Text(statusList[userChallenge14072025List[i].status!].toString() ?? ''),),
                                      Padding(padding: const EdgeInsets.all(2.0), child: Text(userChallenge14072025List[i].numberOfCompletedTasks?.toString() ?? ''),),
                                      Padding(padding: const EdgeInsets.all(2.0), child: Text(userChallenge14072025List[i].finishedDate?.toString() ?? ''),),
                                    ],)
                                  ),  
                                ),
        ],
      ),
    );
  }
}
