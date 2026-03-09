using System.Diagnostics.CodeAnalysis;

namespace CsLox;

internal class Interpreter : Expr.Visitor<object?>
{
    private object? Evaluate(Expr expr)
    {
        return expr.Accept(this);
    }

    public void Interpret(Expr expression)
    {
        try
        {
            var value = Evaluate(expression);
            Console.WriteLine(Stringify(value));
        }
        catch (RuntimeError error)
        {
            Lox.RuntimeError(error);
        }
    }

    private string? Stringify(object? @object)
    {
        if (@object is null)
        {
            return "nil";
        }

        if (@object is double d) {
            return d.ToString("F");
        }

        return @object?.ToString();
    }
    public object? VisitBinaryExpr(Expr.Binary expr)
    {
        var left = Evaluate(expr.Left);
        var right = Evaluate(expr.Right);

        switch (expr.Operator.Type) {
            case TokenType.Greater:
                CheckNumberOperands(expr.Operator, left, right);
                return (double)left > (double)right;
            case TokenType.GreaterEqual:
                CheckNumberOperands(expr.Operator, left, right);
                return (double)left >= (double)right;
            case TokenType.Less:
                CheckNumberOperands(expr.Operator, left, right);
                return (double)left < (double)right;
            case TokenType.LessEqual:
                CheckNumberOperands(expr.Operator, left, right);
                return (double)left <= (double)right;
            case TokenType.Minus:
                CheckNumberOperands(expr.Operator, left, right);
                return (double)left - (double)right;
            case TokenType.Slash:
                CheckNumberOperands(expr.Operator, left, right);
                return (double)left / (double)right;
            case TokenType.Star:
                CheckNumberOperands(expr.Operator, left, right);
                return (double)left * (double)right;
            case TokenType.BangEqual:
                return !Equals(left, right);
            case TokenType.EqualEqual:
                return Equals(left, right);
            case TokenType.Plus when left is double ld && right is double rd:
                return ld + rd;
            case TokenType.Plus when left is string ls && right is string rs:
                return ls + rs;
            case TokenType.Plus:
                throw new RuntimeError(expr.Operator, "Operands must be two numbers or two strings.");
            default:
                throw new NotSupportedException("Unreachable");
        }
    }

    public object? VisitGroupingExpr(Expr.Grouping expr)
    {
        return Evaluate(expr.Expression);
    }

    public object? VisitLiteralExpr(Expr.Literal expr)
    {
        return expr.Value;
    }

    public object? VisitUnaryExpr(Expr.Unary expr)
    {
        var right = Evaluate(expr.Right);

        switch (expr.Operator.Type)
        {
            case TokenType.Minus:
                CheckNumberOperand(expr.Operator, right);
                return -(double)right;
            case TokenType.Bang:
                return !IsTruthy(right);
        }

        // unreachable
        return null;
    }

    private bool IsTruthy(object? @object)
    {
        return @object switch
        {
            null => false,
            bool b => b,
            _ => true
        };
    }

    // [NotNull] ensures callers know operand is non-null after this returns
    private void CheckNumberOperand(Token @operator, [NotNull]object? operand)
    {
        if (operand is double) return;
        throw new RuntimeError(@operator, "Operand must be a number.");
    }

    private void CheckNumberOperands(Token @operator, [NotNull]object? left, [NotNull]object? right)
    {
        if (left is double && right is double) return;
        throw new RuntimeError(@operator, "Operands must be numbers.");
    }
}