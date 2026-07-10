using System;
using System.Collections.Generic;

namespace DesignPattern.Patterns.Behavioral
{
    /// <summary>
    /// 命令模式 (Command)
    /// 将请求封装为对象，从而支持参数化、队列化、日志记录和撤销操作。
    /// 适用场景：撤销/重做、任务队列、宏命令、遥控器。
    /// </summary>
    public static class CommandDemo
    {
        public static void Run()
        {
            Console.WriteLine("\n=== 命令模式 (Command) ===");

            var editor = new TextEditor();
            var history = new CommandHistory();

            ICommand cmd1 = new InsertTextCommand(editor, "Hello");
            cmd1.Execute();
            history.Push(cmd1);

            ICommand cmd2 = new InsertTextCommand(editor, " World");
            cmd2.Execute();
            history.Push(cmd2);

            Console.WriteLine($"当前内容: {editor.Content}");

            history.Undo();
            Console.WriteLine($"撤销后: {editor.Content}");

            history.Undo();
            Console.WriteLine($"再次撤销: {editor.Content}");
        }
    }

    public interface ICommand
    {
        void Execute();
        void Undo();
    }

    public class TextEditor
    {
        public string Content { get; private set; } = "";

        public void Insert(string text) => Content += text;

        public void Delete(int length)
        {
            if (length > Content.Length) length = Content.Length;
            Content = Content.Substring(0, Content.Length - length);
        }
    }

    public class InsertTextCommand : ICommand
    {
        private readonly TextEditor _editor;
        private readonly string _text;

        public InsertTextCommand(TextEditor editor, string text)
        {
            _editor = editor;
            _text = text;
        }

        public void Execute()
        {
            _editor.Insert(_text);
            Console.WriteLine($"[Command] 插入: \"{_text}\"");
        }

        public void Undo()
        {
            _editor.Delete(_text.Length);
            Console.WriteLine($"[Command] 撤销插入: \"{_text}\"");
        }
    }

    public class CommandHistory
    {
        private readonly Stack<ICommand> _history = new Stack<ICommand>();

        public void Push(ICommand command) => _history.Push(command);

        public void Undo()
        {
            if (_history.Count > 0)
                _history.Pop().Undo();
        }
    }
}
